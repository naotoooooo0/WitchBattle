// PracticeSpawner.cs (完全版)

using System.Collections;
using UnityEngine;

public class PracticeSpawner : MonoBehaviour
{
    [Header("DarkBallプレハブ")]
    public GameObject darkBallPrefab;
    
    [Header("発射設定")]
    [SerializeField] private float spawnInterval = 3.0f; // 発射間隔（秒）
    [SerializeField] private float spawnHeightY = 5.0f;  // 発射する高さY座標
    [SerializeField] private float launchSpeed = 10f;    // 前方に進む速度

    [Header("左右のX座標")]
    [SerializeField] private float leftSpawnX = -10f; // 左端のX座標
    [SerializeField] private float rightSpawnX = 10f; // 右端のX座標

    private void Start()
    {
        if (darkBallPrefab == null)
        {
            Debug.LogError("DarkBallプレハブが設定されていません！Inspectorで設定してください。");
            return;
        }

        StartCoroutine(SpawnDarkBallLoop());
    }

    private IEnumerator SpawnDarkBallLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            // 1. 左右どちらから発射するかをランダムに決定
            bool spawnFromRight = (Random.Range(0, 2) == 1); 

            // 2. 発射位置と方向を設定
            float spawnX = spawnFromRight ? rightSpawnX : leftSpawnX;
            float direction = spawnFromRight ? -1f : 1f; 

            Vector3 spawnPosition = new Vector3(spawnX, spawnHeightY, 0);
            
            // 3. DarkBallの生成
            GameObject newBall = Instantiate(darkBallPrefab, spawnPosition, Quaternion.identity);

            // 4. ダメージを無効化 (練習用)
            DarkBall damageComponent = newBall.GetComponent<DarkBall>();
            if (damageComponent != null)
            {
                // ★修正後、この行が機能するようになる
                damageComponent.damage = 0; 
            }
            else
            {
                Debug.LogWarning("DarkBall Prefabに DarkBall コンポーネントが見つかりませんでした。ダメージ無効化に失敗しました。");
            }

            // 5. 発射
            Rigidbody2D rb = newBall.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(direction * launchSpeed, 0f);
            }
        }
    }
}