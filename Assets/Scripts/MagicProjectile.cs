using UnityEngine;
using ClearSky; 

public class MagicProjectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 2f;
    [SerializeField] private int damage = 1;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // DarkBallとの相殺ロジック (タグ: Fire)
        if (collision.CompareTag("Fire"))
        {
            if (collision.GetComponent<DarkBall>() != null)
            {
                Destroy(collision.gameObject); 
                Destroy(gameObject);           
                return;
            }
        }
        
        // Enemy本体へのダメージ処理 (EvilWizardのコライダーの子オブジェクトに衝突)
        if (collision.CompareTag("Enemy"))
        {
            // ★修正: 衝突したコライダーの親から EvilWizardStatus を取得する
            EvilWizardStatus status = collision.GetComponentInParent<EvilWizardStatus>();
            
            // 衝突したオブジェクト自体が親である可能性も考慮 (GetComponentInParentが最も安全)
            if (status == null)
            {
                status = collision.GetComponent<EvilWizardStatus>();
            }

            if (status != null)
            {
                status.TakeDamage(damage);
                Debug.Log($"Fireball applied {damage} damage to EvilWizard.");
            }
            else
            {
                Debug.LogWarning("MagicProjectile: Could not find EvilWizardStatus on " + collision.gameObject.name + " or its parent.");
            }

            Destroy(gameObject);
            return;
        }

        // 地面や壁に当たった場合も消滅
        if (collision.CompareTag("Ground") || collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}