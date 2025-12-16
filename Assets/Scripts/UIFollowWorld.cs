using UnityEngine;

public class UIFollowWorld : MonoBehaviour
{
    public Transform target; // プレイヤーの頭など
    public Vector3 offset = new Vector3(0, 2f, 0); // 頭上オフセット
    private RectTransform rectTransform;
    private Camera cam;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        cam = Camera.main;
    }

    void Update()
    {
        Vector3 screenPos = cam.WorldToScreenPoint(target.position + offset);
        rectTransform.position = screenPos;
    }
}
