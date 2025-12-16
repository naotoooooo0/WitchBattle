using UnityEngine;
using ClearSky;

public class DarkBall : MonoBehaviour
{
    [Header("ダメージ設定")]
    [SerializeField] public float damage = 10f; 
    
    private bool isReflected = false;
    private float initialSpeed;
    public float BaseSpeed => initialSpeed;

    [SerializeField] private float reflectSpeedMultiplier = 1.5f; 

    private void Awake()
    {
        Destroy(gameObject, 5f);
    }
    
    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            initialSpeed = rb.linearVelocity.magnitude;
        }
    }

    public void SetReflected(bool reflected)
    {
        isReflected = reflected;
    }

    // OnCollisionEnter2D は使用しない (両方Trigger ONのため)

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. シールドとの接触（反射）
        if (other.CompareTag("Shield"))
        {
            if (!isReflected)
            {
                Rigidbody2D rb = GetComponent<Rigidbody2D>();
                if (rb == null) return;

                Vector2 currentVelocity = rb.linearVelocity;
                
                // X軸反転計算
                rb.linearVelocity = new Vector2(
                    -currentVelocity.x * reflectSpeedMultiplier,
                    currentVelocity.y * reflectSpeedMultiplier
                );
                
                SetReflected(true);
                Debug.Log($"[REFLECT SUCCESS] DarkBall reflected by Shield (Trigger ON).");
            }
            // 反射処理後も弾は消滅しない
            return;
        }

        // 2. DarkBallとの相殺ロジック (タグ: Fire)
        if (other.CompareTag("Fire"))
        {
            if (other.GetComponent<MagicProjectile>() != null)
            {
                Destroy(other.gameObject); 
                Destroy(gameObject);      
                return;
            }
        }
        
        // 3. Enemy本体へのダメージ処理 (反射時のみ有効)
        if (other.CompareTag("Enemy"))
        {
            if (isReflected)
            {
                EvilWizardStatus status = other.GetComponentInParent<EvilWizardStatus>();
                if (status != null)
                {
                    status.TakeDamage(Mathf.RoundToInt(damage));
                    Debug.Log($"[DAMAGE SUCCESS] Reflected DarkBall hit EvilWizard! Damage: {damage}");
                }
            }
            // 敵に当たっても消滅させない
            return;
        }

        // 4. Player 本体へのダメージ
        if (other.CompareTag("Player"))
        {
            // 反射されている場合は、プレイヤーに当たってもダメージを与えない/消滅しない
            if (isReflected) return; 

            PlayerStatus playerStatus = other.GetComponent<PlayerStatus>();
            SimplePlayerController controller = other.GetComponent<SimplePlayerController>();
            
            if (playerStatus != null)
            {
                playerStatus.TakeDamage(damage);
                if (controller != null)
                {
                    controller.EnterHurtState();
                }
            }
            
            // プレイヤーに当たったらDarkBallも消滅
            Destroy(gameObject);
            return; 
        }
        
        // 5. 地面や壁との衝突で消滅
        if (!other.CompareTag("Enemy") && !other.CompareTag("Fire") && !other.CompareTag("Shield"))
        {
            if (other.CompareTag("Ground") || other.CompareTag("Wall"))
            {
                 Destroy(gameObject);
            }
        }
    }
}