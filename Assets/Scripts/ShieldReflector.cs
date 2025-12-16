using UnityEngine;
using ClearSky; // PlayerStatus, SimplePlayerControllerへの参照用

/// <summary>
/// DarkBallとの衝突を検知し、反射させるロジック
/// </summary>
public class ShieldReflector : MonoBehaviour
{
    // 反射後の速度倍率 (Inspectorで調整可能)
    [SerializeField] private float reflectSpeedMultiplier = 1.5f; 

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // シールドはIs Kinematicで、DarkBallはDynamicである前提
        
        // 衝突相手がDarkBallかどうかをチェック
        DarkBall darkBall = collision.gameObject.GetComponent<DarkBall>();
        if (darkBall == null) return;
        
        // DarkBallのRigidbodyを取得
        Rigidbody2D rb = darkBall.GetComponent<Rigidbody2D>();
        if (rb == null) return;

        // ★反射処理を実行
        
        // 1. 衝突点（法線）を取得
        // OnCollisionEnter2Dでは、ContactPointから衝突面の法線を取得できる
        Vector2 incomingVector = rb.linearVelocity.normalized;
        Vector2 surfaceNormal = collision.contacts[0].normal;
        
        // 2. Unityの組み込み関数で反射ベクトルを計算
        Vector2 reflectedVector = Vector2.Reflect(incomingVector, surfaceNormal);

        // 3. 速度を更新し、倍率を適用
        rb.linearVelocity = reflectedVector * darkBall.BaseSpeed * reflectSpeedMultiplier;
        
        // 4. DarkBallのターゲットをプレイヤーからEvilWizardに変更
        darkBall.SetReflected(true);

        Debug.Log("DarkBall Reflected! New Speed: " + rb.linearVelocity.magnitude);
    }
}