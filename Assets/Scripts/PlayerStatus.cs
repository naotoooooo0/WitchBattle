using UnityEngine;
using System.Collections;
using SimplePlayerController = ClearSky.SimplePlayerController;

namespace ClearSky
{
    [RequireComponent(typeof(PlayerAnimator))]
    public class PlayerStatus : MonoBehaviour
    {
        [Header("HP設定")]
        [SerializeField] private int maxHp = 100;
        public int CurrentHp { get; private set; }
        public bool isAlive = true;

        [Header("SP設定")]
        [SerializeField] private int maxSp = 100;
        [SerializeField] private float spRecoveryPerSecond = 5f;
        private int currentSp;
        public int CurrentSp => currentSp;
        public int MaxSp => maxSp;

        private float spRecoveryTimer = 0f;
        private PlayerAnimator playerAnimator;
        private SimplePlayerController playerController; 
        
        // EvilWizardControllerが参照するための公開コライダー参照フィールド
        [HideInInspector] public Collider2D playerCapsuleCollider;
        [HideInInspector] public Collider2D playerBoxCollider;
        [HideInInspector] public Collider2D playerProjectileTrigger;

        private GameUI gameUI; // UI参照

        void Awake()
        {
            CurrentHp = maxHp;
            currentSp = maxSp;
            playerAnimator = GetComponent<PlayerAnimator>();
            playerController = GetComponent<SimplePlayerController>(); 
            
            // Playerコライダーの参照を自動で取得
            Collider2D[] colliders = GetComponents<Collider2D>();
            
            foreach (Collider2D col in colliders)
            {
                if (!col.isTrigger) 
                {
                    playerCapsuleCollider = col; // 物理衝突用 (Is Trigger OFF)
                }
                else 
                {
                    if (playerBoxCollider == null)
                    {
                         playerBoxCollider = col; // トリガー用 (Is Trigger ON, 1つ目)
                    }
                    else
                    {
                         playerProjectileTrigger = col; // Projectile検知用 (Is Trigger ON, 2つ目)
                    }
                }
            }
            
            if (playerCapsuleCollider == null || playerBoxCollider == null || playerProjectileTrigger == null)
            {
                 Debug.LogError("PlayerStatus: 必要なコライダー参照の自動取得に失敗しました。Playerに3つのコライダーが正しくアタッチされているか確認してください。");
            }

            // ★修正点: FindObjectOfType を FindFirstObjectByType に変更
            gameUI = FindFirstObjectByType<GameUI>(); 
            
            // 初回起動時にUIを初期化
            if (gameUI != null)
            {
                gameUI.UpdateStatusUI(CurrentHp, maxHp, currentSp, maxSp);
            }
        }

        void Update()
        {
            AutoRecoverSP();
        }

        // --- HP管理 ---
        public void TakeDamage(float amount)
        {
            if (!isAlive || amount <= 0) return;
            
            int damageAmount = Mathf.RoundToInt(amount);

            // TODO: ガード判定ロジックをここに追加

            CurrentHp -= damageAmount;
            CurrentHp = Mathf.Max(CurrentHp, 0);

            if (playerAnimator != null) playerAnimator.Hurt();
            
            // 被弾時にコントローラーに Hurt 状態への移行を依頼
            if (playerController != null)
            {
                playerController.EnterHurtState();
            }

            Debug.Log($"[PLAYER HP] Damaged by EvilWizard. HP: {CurrentHp} (-{damageAmount})");
            
            // UI更新の呼び出し
            if (gameUI != null) 
            {
                 gameUI.UpdateStatusUI(CurrentHp, maxHp, currentSp, maxSp);
            }

            if (CurrentHp == 0) Die();
        }
        
        private void Die()
        {
            isAlive = false; 
            if (playerAnimator != null) playerAnimator.Die(); // Dieアニメーション再生開始
            
            // SimplePlayerControllerを無効化
            if (playerController != null)
            {
                playerController.enabled = false;
            }
            
            // ★重要修正: UI表示ロジックを削除 (アニメーションイベントに委譲)
            // if (gameUI != null) { gameUI.ShowLoseScreen(); } <-- 削除

            Debug.Log("Player Died");
        }
        
        // ★新規メソッド: アニメーションイベントから呼び出される
        /// <summary>
        /// Dieアニメーション終了時にGameUIにLose画面の表示を依頼する
        /// </summary>
        public void OnDeathAnimationFinished()
        {
            if (gameUI != null)
            {
                gameUI.ShowLoseScreen();
            }
            Debug.Log("Game Over UI triggered after Die animation.");
        }

        public void Heal(int amount)
        {
            if (amount <= 0) return;
            CurrentHp = Mathf.Min(CurrentHp + amount, maxHp);
            
            // UI更新の呼び出し
            if (gameUI != null) 
            {
                 gameUI.UpdateStatusUI(CurrentHp, maxHp, currentSp, maxSp);
            }
        }

        // --- SP管理 ---
        public bool TryConsumeSP(int amount)
        {
            if (currentSp >= amount)
            {
                currentSp -= amount;
                
                // UI更新の呼び出し
                if (gameUI != null) 
                {
                     gameUI.UpdateStatusUI(CurrentHp, maxHp, currentSp, maxSp);
                }
                
                return true;
            }
            return false;
        }

        public void RecoverSP(int amount)
        {
            currentSp = Mathf.Min(currentSp + amount, maxSp);
            
            // UI更新の呼び出し
            if (gameUI != null) 
            {
                 gameUI.UpdateStatusUI(CurrentHp, maxHp, currentSp, maxSp);
            }
        }

        private void AutoRecoverSP()
        {
            if (currentSp >= maxSp) return;

            spRecoveryTimer += Time.deltaTime;
            if (spRecoveryTimer >= 1f)
            {
                RecoverSP(Mathf.RoundToInt(spRecoveryPerSecond));
                spRecoveryTimer = 0f;
            }
        }
    }
}