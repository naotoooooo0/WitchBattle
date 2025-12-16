using UnityEngine;
using System.Collections;
using ClearSky; 

public class EvilWizardController : MonoBehaviour
{
    // --- 調整可能な設定 ---
    [Header("移動速度")]
    public float walkSpeed = 2f;
    public float runSpeed = 4f;

    [Header("ジャンプ")]
    public float jumpForce = 7f;
    public float jumpHorizontalSpeed = 2f;

    [Header("Projectile設定")]
    public float projectileSpeed = 5f;
    public float projectileMaxDistance = 10f;  
    public float smallDamage = 5f;             // 横移動パートのダメージ
    public float bigDamage = 20f;              // 爆発パートのダメージ
    public float explosionRadius = 3.0f;       

    [Header("DarkBall設定")]
    public GameObject darkBallPrefab;     
    public Transform darkBallSpawnPoint; 
    public float darkBallSpeed = 7f;     

    [Header("コライダー参照")]
    [SerializeField] private Collider2D projectileTriggerCollider; // EvilWizard側のトリガーコライダー

    [Header("プレイヤー")]
    public Transform player;

    [Header("距離設定")]
    public float tooFarDistance = 8f; // 緊急追跡開始距離
    public float stopDistance = 0.5f; // 停止距離

    [Header("行動確率(0~1)")]
    [Range(0f, 1f)] public float walkChance = 0.4f;
    [Range(0f, 1f)] public float jumpChance = 0.2f;
    [Range(0f, 1f)] public float attackChance = 0.2f; 
    [Range(0f, 1f)] public float runChance = 0.0f;      
    [Range(0f, 1f)] public float projectileChance = 0.2f; 
    
    [Header("Run確率調整")]
    [SerializeField] private float runChanceMultiplier = 2.0f;

    [Header("AI間隔")]
    public float decisionInterval = 1.0f;
    
    // --- 内部状態 ---
    private Animator anim;
    private Rigidbody2D rb;
    private float decisionTimer;
    private int direction = 1;
    private Vector3 originalScale;
    private Vector2 projectileStartPosition; 
    
    private enum LastAction { None, Walk, Jump, Attack, Projectile, Run }
    private LastAction lastAction = LastAction.None;

    private int projectileLaunchDirection = 0; 
    private bool isActionPlaying = false; 
    private bool isRunning = false;       
    private bool isGrounded = true;       
    private bool isProjectileMoving = false; 
    
    // ダメージ判定フラグ (各パートで独立)
    private bool hasDealtSmallDamage = false; 
    private bool hasDealtBigDamage = false; 
    private bool isExplosionPhase = false; // アニメーションイベントで切り替わるパートフラグ

    // メインの床用コライダーの参照
    private Collider2D mainCollider; 

    public bool IsProjectileAction => isActionPlaying && lastAction == LastAction.Projectile;

    void Awake()
    {
        EvilWizardStatus status = GetComponent<EvilWizardStatus>();
        if (status == null) Debug.LogError("EvilWizardStatusがありません！");
        
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 1f;
        originalScale = transform.localScale;
        decisionTimer = decisionInterval;

        mainCollider = GetComponent<Collider2D>(); 
        if (mainCollider == null) Debug.LogError("EvilWizardにメインコライダーがありません！");

        if (projectileTriggerCollider != null)
        {
            projectileTriggerCollider.enabled = false;
        }
    }

    void Update()
    {
        EvilWizardStatus status = GetComponent<EvilWizardStatus>();
        ClearSky.PlayerStatus playerStatus = player?.GetComponent<ClearSky.PlayerStatus>();

        // プレイヤー死亡時の停止ロジック (isAliveは既にpublicであるためアクセス可能)
        if (player == null || !status.isAlive || (playerStatus != null && !playerStatus.isAlive)) 
        {
            rb.linearVelocity = Vector2.zero;
            StopAllCoroutines();
            isActionPlaying = false; 
            isRunning = false;
            isProjectileMoving = false; 
            SetIdle(); 
            return;
        }

        if (!isProjectileMoving)
        {
            direction = (player.position.x > transform.position.x) ? 1 : -1;
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x) * direction, originalScale.y, originalScale.z);
        }

        float distance = Vector2.Distance(transform.position, player.position);

        // 1. 絶対割り込み禁止: アクション実行中はスキップ
        if (isActionPlaying) 
        {
            // アクション中に停止距離に入った場合の強制キャンセル
            if (distance <= stopDistance)
            {
                StopAllCoroutines(); 
                isActionPlaying = false; 
                SetIdle(); 
            }
            return; 
        }
        
        // 2. 停止判定 (Idle)
        if (distance <= stopDistance)
        {
            if (rb.linearVelocity.x != 0) 
            {
                SetIdle(); 
            }
            return;
        }
        
        // 3. ランダム行動の実行
        decisionTimer -= Time.deltaTime;
        if (decisionTimer <= 0f)
        {
            MakeRandomDecision();
            decisionTimer = decisionInterval;
        }
    }

    void FixedUpdate()
    {
        // 物理移動の優先順位制御
        if (isActionPlaying) 
        {
            if (isRunning) // Run移動
            {
                MoveTowardsPlayer(runSpeed);
            }
            else if (isProjectileMoving) // Projectile移動 (横移動パート中のみ)
            {
                MoveTowardsPlayer(projectileSpeed);
                CheckProjectileDistance();
            }
            else if (lastAction == LastAction.Walk) // Walk移動
            {
                MoveTowardsPlayer(walkSpeed);
            }
            else if (!isGrounded && rb.linearVelocity.y != 0) // Jump中の横移動
            {
                rb.linearVelocity = new Vector2(direction * jumpHorizontalSpeed, rb.linearVelocity.y);
            }
        }
        else 
        {
            // Idle状態では停止
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            
            if (isActionPlaying) 
            {
                StopAllCoroutines(); 
                isActionPlaying = false;
                SetIdle();
            }
        }
    }

    private void SetIdle()
    {
        isRunning = false;
        isProjectileMoving = false;
        isExplosionPhase = false; 
        lastAction = LastAction.None; 
        anim.Play("Idle"); 

        // EvilWizard側のコライダーを元に戻す
        if (mainCollider != null) mainCollider.enabled = true;
        if (projectileTriggerCollider != null) projectileTriggerCollider.enabled = false;
        
        // Player側のコライダー操作ロジックは全て削除済み
    }

    private void MoveTowardsPlayer(float speed)
    {
        float moveX;
        
        if (isProjectileMoving)
        {
             moveX = projectileLaunchDirection * speed;
             rb.linearVelocity = new Vector2(moveX, 0); 
        }
        else
        {
             moveX = direction * speed;
             rb.linearVelocity = new Vector2(moveX, rb.linearVelocity.y);
        }
    }

    private void CheckProjectileDistance()
    {
        // 距離超過による爆発パートへの強制移行
        if (hasDealtBigDamage) return; 
        
        if (Vector2.Distance(projectileStartPosition, transform.position) >= projectileMaxDistance)
        {
            StartExplosionPhase();
        }
    }

    private void MakeRandomDecision()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        
        float currentRunChance = runChance;
        if (distance >= tooFarDistance)
        {
            currentRunChance *= runChanceMultiplier;
        }

        float total = walkChance + jumpChance + attackChance + currentRunChance + projectileChance;
        float roll;

        LastAction chosenAction = LastAction.None; 
        int maxAttempts = 10;
        int attempt = 0;

        do
        {
            attempt++;
            roll = Random.value * total;

            if (roll < walkChance)
                chosenAction = LastAction.Walk;
            else if (roll < walkChance + jumpChance)
            {
                 if (!isGrounded) continue;
                 chosenAction = LastAction.Jump;
            }
            else if (roll < walkChance + jumpChance + attackChance)
                chosenAction = LastAction.Attack;
            else if (roll < walkChance + jumpChance + attackChance + currentRunChance) 
                chosenAction = LastAction.Run;
            else
                chosenAction = LastAction.Projectile;
            
            if (attempt >= maxAttempts) break; 

        } 
        // 連続行動禁止ロジック
        while (chosenAction == lastAction);


        if (chosenAction == LastAction.Walk)
        {
            anim.Play("Walk");
            isActionPlaying = true; 
            lastAction = LastAction.Walk;
            StartCoroutine(WalkTimeWait()); // 時間制御
        }
        else if (chosenAction == LastAction.Run)
        {
            anim.Play("Run");
            isActionPlaying = true; 
            isRunning = true;
            lastAction = LastAction.Run;
        }
        else if (chosenAction == LastAction.Jump)
        {
            anim.Play("Jump");
            isActionPlaying = true; 
            isGrounded = false;
            lastAction = LastAction.Jump;
        }
        else if (chosenAction == LastAction.Attack)
        {
            anim.Play("Attack");
            isActionPlaying = true; 
            // ShootDarkBall()はアニメーションイベントに委任
            lastAction = LastAction.Attack;
        }
        else if (chosenAction == LastAction.Projectile)
        {
            anim.Play("Projectile");
            isActionPlaying = true; 
            lastAction = LastAction.Projectile;
        }
    }
    
    private IEnumerator WalkTimeWait()
    {
        yield return new WaitForSeconds(Random.Range(1f, 3f)); 
        
        if (isActionPlaying) 
        {
            isActionPlaying = false; 
            SetIdle();
        }
    }
    
    // ------------------- アニメーションイベント関数 -------------------
    
    public void JumpUp()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); 
    }

    public void JumpEnd()
    {
        isGrounded = true; 
        isActionPlaying = false; 
        SetIdle();
    }
    
    public void RunEnd()
    {
        isRunning = false;
        isActionPlaying = false; 
        SetIdle();
    }
    
    public void AttackEnd()
    {
        isActionPlaying = false; 
        SetIdle();
    }

    public void StartProjectileMove()
    {
        isProjectileMoving = true;
        projectileStartPosition = transform.position; 
        
        projectileLaunchDirection = direction; 
        
        // EvilWizard側のコライダー切り替え
        if (mainCollider != null) mainCollider.enabled = false;
        if (projectileTriggerCollider != null) projectileTriggerCollider.enabled = true;

        // Player側のコライダー操作ロジックは全て削除済み
        
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        // ダメージフラグとパートをリセット
        hasDealtSmallDamage = false; 
        hasDealtBigDamage = false; 
        isExplosionPhase = false; 
    }
    
    // アニメーションイベント: 横移動アニメと爆発アニメの境目に設定
    public void StartExplosionPhase()
    {
        if (isExplosionPhase) return;

        isExplosionPhase = true;
        isProjectileMoving = false; // 横移動パート終了 = 移動停止
        rb.linearVelocity = Vector2.zero;
        
        Debug.Log("--- Projectile: Explosion Phase Started. Movement Halted. ---");
    }

    // Projectileアニメーションの任意のタイミングで呼ばれる（視覚・聴覚エフェクト用）
    public void ProjectileExplosion()
    {
        // 爆発音やエフェクトの再生処理をここに追加します。
    }

    public void StopProjectileMove()
    {
        // 爆発処理がまだなら実行
        if(!hasDealtBigDamage) ProjectileExplosion(); 

        // EvilWizard側のコライダーを元に戻す
        if (mainCollider != null) mainCollider.enabled = true;
        if (projectileTriggerCollider != null) projectileTriggerCollider.enabled = false;

        // Player側のコライダー操作ロジックは削除済み
        
        rb.gravityScale = 1f; // 重力を元に戻す
        rb.linearVelocity = Vector2.zero; // 最終的に速度をゼロにして沈み込みを防止
        
        isActionPlaying = false; 
        SetIdle();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[DEBUG] OnTriggerEnter2D hit {other.gameObject.name} (isExplosionPhase: {isExplosionPhase})");

        if (other.CompareTag("Player"))
        {
            PlayerStatus playerStatus = other.GetComponent<ClearSky.PlayerStatus>();
            if (playerStatus == null) return;
            
            if (isExplosionPhase) // 爆発パート (大ダメージ)
            {
                if (!hasDealtBigDamage)
                {
                    playerStatus.TakeDamage(bigDamage); 
                    hasDealtBigDamage = true;
                    Debug.Log($"[BIG DMG] Applied {bigDamage} damage during Explosion Phase.");
                }
            }
            else // 横移動パート (小ダメージ)
            {
                if (!hasDealtSmallDamage)
                {
                    playerStatus.TakeDamage(smallDamage); 
                    hasDealtSmallDamage = true;
                    Debug.Log($"[SMALL DMG] Applied {smallDamage} damage during Movement Phase.");
                }
            }
        }
        
        // 障害物（地面/壁）に接触した場合、横移動を停止させるため爆発パートへ移行
        else if ((other.CompareTag("Ground") || other.CompareTag("Wall")) && !isExplosionPhase)
        {
            StartExplosionPhase();
        }
    }
    
    private void ShootDarkBall()
    {
        if (darkBallPrefab == null)
        {
            Debug.LogWarning("DarkBallPrefabが設定されていません！インスペクターを確認してください。");
            return;
        }
        
        Vector3 shootPos = darkBallSpawnPoint != null ? darkBallSpawnPoint.position : transform.position;
        
        GameObject darkBall = Instantiate(darkBallPrefab, shootPos, Quaternion.identity);
        
        Rigidbody2D rb = darkBall.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(direction * darkBallSpeed, 0); 
        }
        else
        {
            Debug.LogError("DarkBall Prefabに Rigidbody2D がアタッチされていません！");
        }
        
        Debug.Log($"DarkBall shot in direction: {direction} at speed: {darkBallSpeed}");
    }
}