using UnityEngine;

public class SkeltonAI : MonoBehaviour
{
    [SerializeField] private Transform player;   // プレイヤーの位置
    [SerializeField] private float walkDistance = 5f;   // 歩き始める距離
    [SerializeField] private float runDistance = 2f;    // 走り始める距離
    [SerializeField] private float moveSpeedWalk = 1.5f;
    [SerializeField] private float moveSpeedRun = 3f;

    private Animator anim;
    private Rigidbody2D rb;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > walkDistance)
        {
            // プレイヤーから遠い → Idle
            anim.SetBool("isWalking", false);
            anim.SetBool("isRunning", false);
            rb.linearVelocity = Vector2.zero;
        }
        else if (distance > runDistance)
        {
            // 歩く距離内 → Walk
            anim.SetBool("isWalking", true);
            anim.SetBool("isRunning", false);
            MoveTowardsPlayer(moveSpeedWalk);
        }
        else
        {
            // 近距離 → Run + Attack
            anim.SetBool("isWalking", false);
            anim.SetBool("isRunning", true);
            MoveTowardsPlayer(moveSpeedRun);

            // 攻撃トリガー
            if (!anim.GetCurrentAnimatorStateInfo(0).IsName("Attack_2"))
            {
                anim.SetTrigger("attack");
            }
        }

        // 向きをプレイヤーに合わせる
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);
    }

    private void MoveTowardsPlayer(float speed)
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * speed, rb.linearVelocity.y);
    }
}
