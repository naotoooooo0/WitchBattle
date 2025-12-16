using UnityEngine;
using System.Collections;

namespace ClearSky
{
    public class SimplePlayerController : MonoBehaviour
    {
        [Header("移動とジャンプの設定")]
        [SerializeField] private float movePower = 10f;
        [SerializeField] private float jumpPower = 15f;

        [Header("ガード設定")]
        [SerializeField] private float guardDuration = 1.0f;
        [SerializeField] private float guardCooldown = 0;
        [SerializeField] private int guardSpCost = 3;

        [Header("シールド設定")]
        [SerializeField] private GameObject shield;
        
        [Header("ファイヤーボール設定")]
        [SerializeField] private int fireballSpCost = 5;
        [SerializeField] private MagicManager magicManager;
        
        [Header("Hurt設定")] 
        [SerializeField] private float hurtDuration = 0.5f; 

        // 内部状態
        private Rigidbody2D rb;
        private Animator anim;
        private Vector3 originalScale;
        private int direction = 1;
        private bool isJumping = false;
        private bool alive = true;

        private bool canGuard = true;
        private bool isGuard = false;
        private bool isHurt = false; // Hurt状態フラグ

        private ClearSky.PlayerStatus playerStatus;

        public int Direction => direction;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
            originalScale = transform.localScale;
            
            // PlayerStatusの参照
            playerStatus = GetComponent<ClearSky.PlayerStatus>(); 

            if (shield != null)
                shield.SetActive(false);
        }

        void Update()
        {
            Restart();

            // 死亡時またはHurt状態の場合、操作をブロック
            if (!alive || isHurt) 
            {
                return; // 操作のみ停止。慣性はそのまま。
            }

            Guard();
            Attack();
            Jump();
            Run();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            anim.SetBool("isJump", false);
        }

        // DarkBallから呼ばれ、被弾状態へ移行する
        public void EnterHurtState()
        {
            if (isHurt || !alive) return;

            isHurt = true;
            
            StartCoroutine(ExitHurtStateAfterDelay(hurtDuration));
        }

        private IEnumerator ExitHurtStateAfterDelay(float duration)
        {
            yield return new WaitForSeconds(duration);
            isHurt = false;
        }

        void Run()
        {
            if (isGuard) return;

            float moveInput = Input.GetAxisRaw("Horizontal");
            Vector3 moveVelocity = Vector3.zero;
            anim.SetBool("isRun", false);

            if (moveInput != 0)
            {
                direction = moveInput < 0 ? -1 : 1;
                moveVelocity = direction < 0 ? Vector3.left : Vector3.right;
                transform.localScale = new Vector3(Mathf.Abs(originalScale.x) * direction, originalScale.y, originalScale.z);

                if (!anim.GetBool("isJump")) anim.SetBool("isRun", true);
            }

            transform.position += moveVelocity * movePower * Time.deltaTime;
        }

        void Jump()
        {
            if (isGuard) return;

            if ((Input.GetButtonDown("Jump") || Input.GetAxisRaw("Vertical") > 0) && !anim.GetBool("isJump"))
            {
                isJumping = true;
                anim.SetBool("isJump", true);
            }

            if (!isJumping) return;

            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            isJumping = false;
        }

        void Attack()
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                if (playerStatus != null && playerStatus.TryConsumeSP(fireballSpCost))
                {
                    anim.SetTrigger("attack");
                    if (magicManager != null)
                        magicManager.SpawnMagic(Direction);
                }
                else
                {
                    Debug.Log("SP不足でファイヤーボールを撃てない");
                }
            }
        }

        void Restart()
        {
            if (Input.GetKeyDown(KeyCode.Alpha0))
            {
                anim.SetTrigger("idle");
                alive = true;
            }
        }

        void Guard()
        {
            if (Input.GetKeyDown(KeyCode.G) && canGuard)
            {
                if (playerStatus != null && playerStatus.TryConsumeSP(guardSpCost))
                {
                    StartCoroutine(DoGuardCoroutine());
                }
                else
                {
                    Debug.Log("SP不足でガードできない");
                }
            }
        }

        private IEnumerator DoGuardCoroutine()
        {
            canGuard = false;
            isGuard = true;

            anim.SetBool("isGuard", true);
            if (shield != null) shield.SetActive(true);

            yield return new WaitForSeconds(guardDuration);

            anim.SetBool("isGuard", false);
            isGuard = false;
            if (shield != null) shield.SetActive(false);

            yield return new WaitForSeconds(guardCooldown);
            canGuard = true;
        }
    }
}