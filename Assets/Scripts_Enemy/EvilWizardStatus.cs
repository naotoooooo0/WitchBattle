using UnityEngine;
using ClearSky;

namespace ClearSky
{
    [RequireComponent(typeof(Animator))]
    public class EvilWizardStatus : MonoBehaviour
    {
        [Header("HP設定")]
        [SerializeField] private int maxHp = 20;
        private int currentHp;
        public int CurrentHp => currentHp;

        private Animator anim;
        private EvilWizardController controller;
        public bool isAlive = true;

        [Header("UI参照")]
        [SerializeField] private GameObject clearUI;

        private GameUI gameUI; // UI参照

        void Awake()
        {
            currentHp = maxHp;
            anim = GetComponent<Animator>();
            controller = GetComponent<EvilWizardController>();
            
            // ★修正: GameUIの参照をFindObjectOfTypeで確実に行う
            gameUI = FindFirstObjectByType<GameUI>(); 

            // 初回起動時にUIを初期化
            if (gameUI != null)
            {
                gameUI.UpdateEnemyStatusUI(currentHp, maxHp);
            }
        }

        /// <summary>
        /// ダメージを受ける
        /// </summary>
        public void TakeDamage(int amount)
        {
            if (!isAlive || amount <= 0) return;
            
            EvilWizardController controller = GetComponent<EvilWizardController>();

            // Projectile中は無敵 (Fireballからの防御)
            if (controller != null && controller.IsProjectileAction)
            {
                Debug.Log("EvilWizard is invincible during Projectile action (Player Fireball blocked).");
                return;
            }

            currentHp -= amount;
            currentHp = Mathf.Max(currentHp, 0);

            // ★修正: UI更新の呼び出し (UIが動かない原因の解消)
            if (gameUI != null)
            {
                gameUI.UpdateEnemyStatusUI(currentHp, maxHp);
            }

            Debug.Log($"[ENEMY HP] EvilWizard Damaged. Current HP: {currentHp} (-{amount})");

            if (currentHp == 0)
            {
                Die();
            }
        }

        /// <summary>
        /// 死亡処理
        /// </summary>
        private void Die()
        {
            if (!isAlive) return;
            isAlive = false;

            // コントローラーを無効化（移動・AI停止）
            if (controller != null)
            {
                controller.StopAllCoroutines(); 
                controller.enabled = false;
            }

            // 死亡アニメーションを再生
            if (anim != null)
                anim.Play("Death");
            
            // Clear画面表示はアニメーションイベントに委譲
            Debug.Log("Evil Wizard Defeated. Waiting for animation end.");
        }

        // アニメーションイベントから呼ぶ
        public void OnDeathAnimationFinished()
        {
            // Clear画面表示
            if (gameUI != null)
            {
                gameUI.ShowClearScreen();
            }
            Destroy(gameObject);
        }
    }
}