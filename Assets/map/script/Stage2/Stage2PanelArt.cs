using UnityEngine;
using UnityEngine.UI;

/// <summary>Phase 30 임시 아트 슬롯. sprite 에 정식 이미지를 넣으면 placeholder(임시 텍스트)가 숨겨진다(D-10).</summary>
public class Stage2PanelArt : MonoBehaviour
{
    [SerializeField] private Sprite sprite;
    [SerializeField] private Image image;
    [SerializeField] private GameObject placeholder;

    private void OnEnable()
    {
        bool has = sprite != null;
        if (image != null)
        {
            image.sprite = sprite;
            image.color = has ? Color.white : new Color(0.08f, 0.1f, 0.12f, 0.95f);
        }
        if (placeholder != null) placeholder.SetActive(!has);
    }
}
