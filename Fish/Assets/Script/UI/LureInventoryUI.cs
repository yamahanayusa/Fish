using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LureInventoryUI : MonoBehaviour
{
    [Header("UIパーツ参照")]
    [SerializeField] private RectTransform visualContainer;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private TextMeshProUGUI countText;

    [Header("色設定")]
    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color emptyColor = new Color(1f, 0.4f, 0.4f, 0.7f); // 0個のときは赤みがかった半透明

    [Header("切り替え時の演出")]
    [SerializeField] private float popScale = 1.15f;
    [SerializeField] private float recoverSpeed = 12f;

    private Vector3 targetScale = Vector3.one;

    private void Update()
    {
        if (visualContainer != null)
        {
            visualContainer.localScale = Vector3.Lerp(visualContainer.localScale, targetScale, Time.deltaTime * recoverSpeed);
        }
    }

    /// <summary>
    /// ルアー表示を更新する（isSwitched = true のときは弾む演出を再生）
    /// </summary>
    public void Refresh(LureStack currentLure, bool isSwitched = false)
    {
        if (keyText != null)
        {
            keyText.text = "[B]";
        }

        bool hasStock = currentLure.num_ > 0;

        if (countText != null)
        {
            countText.text = currentLure.num_.ToString();
            countText.color = hasStock ? availableColor : emptyColor;
        }

        if (iconImage != null)
        {
            if (currentLure.icon_ != null)
            {
                iconImage.gameObject.SetActive(true);
                iconImage.enabled = true;
                iconImage.sprite = currentLure.icon_;
                iconImage.color = hasStock ? availableColor : emptyColor;
            }
            else
            {
                iconImage.enabled = false;
            }
        }

        if (isSwitched && visualContainer != null)
        {
            visualContainer.localScale = Vector3.one * popScale;
        }
    }
}