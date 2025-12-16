using UnityEngine;
using System.Collections;
using ClearSky; 

namespace ClearSky
{
    public class MagicManager : MonoBehaviour
    {
        [SerializeField] private GameObject magicPrefab;
        [SerializeField] private float magicSpeed = 10f;
        [SerializeField] private Transform magicSpawnPoint;
        [SerializeField] private float magicIntervalTime = 0.5f;

        private bool isInterval = false;

        public void SpawnMagic(int dir)
        {
            if (magicSpawnPoint == null || magicPrefab == null)
            {
                Debug.LogWarning("MagicManagerの設定が足りない");
                return;
            }

            if (isInterval) return;

            Vector3 shootPos = magicSpawnPoint.position;
            GameObject magic = GameObject.Instantiate(magicPrefab, shootPos, Quaternion.identity);
            
            // Fireballには DarkBallとの相殺に必要なタグを設定
            magic.tag = "Fire";
            
            // Fireballの実体スクリプトがPrefabにアタッチされていない場合に追加
            if (magic.GetComponent<MagicProjectile>() == null)
            {
                 // MagicProjectileが存在しない場合、コンポーネントを追加します
                 // MagicProjectileが存在する場合は、この行は警告を出す可能性があるため、
                 // Prefabに既にアタッチされている場合はこの行は削除してください。
                 magic.AddComponent<MagicProjectile>();
            }

            Rigidbody2D rb = magic.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = new Vector2(dir * magicSpeed, 0);

            StartCoroutine(MagicInterval());
        }

        IEnumerator MagicInterval()
        {
            isInterval = true;
            yield return new WaitForSeconds(magicIntervalTime);
            isInterval = false;
        }
    }
}