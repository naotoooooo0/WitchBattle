using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using TMPro; // TextMeshProを使用
using System.Collections;

public class GameUI : MonoBehaviour
{
    [Header("Game Over UI")]
    [SerializeField] private GameObject clearGroupUI; 
    [SerializeField] private GameObject loseGroupUI;  

    [Header("Return Button Control")]
    [SerializeField] private GameObject returnButtonGameObject;
    [SerializeField] private float buttonDelaySeconds = 2.0f;

    [Header("Player Status UI")] 
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private Slider spSlider;
    [SerializeField] private TextMeshProUGUI spText;

    [Header("Enemy Status UI")] 
    [SerializeField] private Slider enemyHpSlider; 

    [Header("Color Settings")]
    [SerializeField] private Color fullHpColor = Color.green;     // 高いHP時の色 (緑)
    [SerializeField] private Color lowHpColor = Color.red;        // 低いHP時の色 (赤)
    [SerializeField] private float lowHpThreshold = 0.25f;       // HPが低いと判定する閾値 (25%以下)

    private Image hpFillImage; 
    private Image enemyHpFillImage; 
    private Image spFillImage; 

    private Animator clearAnimator;
    private Animator loseAnimator;

    private void Awake() 
    {
        // Animatorコンポーネントを事前に取得
        if (clearGroupUI != null) clearAnimator = clearGroupUI.GetComponent<Animator>();
        if (loseGroupUI != null) loseAnimator = loseGroupUI.GetComponent<Animator>();

        // Fill Imageの参照を取得
        if (hpSlider != null) 
            hpFillImage = hpSlider.fillRect?.GetComponent<Image>();
        if (spSlider != null)
            spFillImage = spSlider.fillRect?.GetComponent<Image>();
        if (enemyHpSlider != null) 
            enemyHpFillImage = enemyHpSlider.fillRect?.GetComponent<Image>();
            
        // 初期状態でUIとボタンを非表示に
        if (clearGroupUI != null) clearGroupUI.SetActive(false);
        if (loseGroupUI != null) loseGroupUI.SetActive(false);
        if (returnButtonGameObject != null) returnButtonGameObject.SetActive(false);

        // ★修正点: SPゲージと敵HPゲージの色を固定するロジックを削除
        // Inspectorで設定された色を使用するため、コードでは何も操作しません。
        /*
        if (spFillImage != null)
        {
             // 削除: spFillImage.color = new Color(0.2f, 0.2f, 1f, 1f); 
        }
        if (enemyHpFillImage != null)
        {
             // 削除: enemyHpFillImage.color = Color.magenta; 
        }
        */

        Time.timeScale = 1f; 
    }
    
    public void ShowClearScreen()
    {
        if (clearGroupUI != null)
        {
            clearGroupUI.SetActive(true);
            if (clearAnimator != null)
            {
                clearAnimator.Play("Clear_Stamp"); 
            }
            Time.timeScale = 0f; 
            StartCoroutine(DelayedShowButton(returnButtonGameObject, buttonDelaySeconds)); 
            
            Debug.Log("GAME CLEAR UI SHOWN.");
        }
    }

    public void ShowLoseScreen()
    {
        if (loseGroupUI != null)
        {
            loseGroupUI.SetActive(true);
            if (loseAnimator != null)
            {
                loseAnimator.Play("Lose_Bounce"); 
            }
            Time.timeScale = 0f;
            StartCoroutine(DelayedShowButton(returnButtonGameObject, buttonDelaySeconds)); 
            
            Debug.Log("GAME LOSE UI SHOWN.");
        }
    }
    
    private IEnumerator DelayedShowButton(GameObject buttonObject, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        if (buttonObject != null)
        {
            buttonObject.SetActive(true);
        }
    }

    public void ReturnToStartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene"); 
    }

    public void UpdateStatusUI(int currentHp, int maxHp, int currentSp, int maxSp)
    {
        float hpRatio = (float)currentHp / maxHp;

        // 1. HPゲージの更新と二段階色変更
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHp;
            hpSlider.value = currentHp;
        }
        if (hpText != null)
        {
            hpText.text = $"{currentHp} / {maxHp}"; 
        }
        
        // 二段階のHPカラーロジック
        if (hpFillImage != null)
        {
            hpFillImage.color = (hpRatio <= lowHpThreshold) ? lowHpColor : fullHpColor;
        }


        // 2. SPゲージの更新
        if (spSlider != null)
        {
            spSlider.maxValue = maxSp;
            spSlider.value = currentSp;
        }
        if (spText != null)
        {
            spText.text = $"{currentSp} / {maxSp}";
        }
    }

    /// <summary>
    /// EvilWizardの現在のHPをUIに反映する (HPの値は非公開)
    /// </summary>
    public void UpdateEnemyStatusUI(int currentHp, int maxHp)
    {
        if (enemyHpSlider != null)
        {
            enemyHpSlider.maxValue = maxHp;
            enemyHpSlider.value = currentHp;
        }
        // 敵HPは秘密のため、HPの数値表示ロジックは実装しない
        
        // 敵HPゲージの色はInspectorで設定された色を使用
    }
}