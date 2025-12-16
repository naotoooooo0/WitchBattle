using UnityEngine;
using UnityEngine.SceneManagement; // シーンのロード機能に必須

public class SceneLoader : MonoBehaviour
{
    // 遷移先のシーン名をInspectorから設定できるようにする
    [SerializeField] private string targetSceneName = "GameScene"; 

    /// <summary>
    /// UIボタンのOnClickイベントから呼び出され、ゲーム本編シーンをロードする。
    /// </summary>
    public void LoadGameScene()
    {
        // SceneManager.LoadScene()で指定されたシーンに切り替える
        SceneManager.LoadScene(targetSceneName);
        
        // Time.timeScaleが0になっていた場合のリセット（念のため）
        // Time.timeScale = 1f; 
        
        Debug.Log($"シーンを {targetSceneName} に遷移します。");
    }
}