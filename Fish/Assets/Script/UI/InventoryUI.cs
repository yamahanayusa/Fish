using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [System.Serializable]
    public struct SlotUI
    {
        public RectTransform visualContainer; // 上下に動かす見た目全体の親（Visual）
        public Image backgroundImage;         // すりガラス風の背景
        public Image frameImage;              // 選択時に表示する白い枠線
        public Image iconImage;               // アイテムのアイコン画像
        public TextMeshProUGUI numberText;    // スロット番号（1, 2, 3）
    }

    [Header("スロットUI（3つ分）")]
    [SerializeField] private SlotUI[] slots = new SlotUI[3];

    [Header("選択時の浮き上がり設定")]
    [Tooltip("選択中のスロットが上にずれる高さ（ピクセル）")]
    [SerializeField] private float selectedOffsetY = 16f;
    [Tooltip("スライドの滑らかさ（大きいほど素早く動く）")]
    [SerializeField] private float moveSpeed = 15f;

    [Header("見た目・色設定")]
    [SerializeField] private bool hideFistIcon = false;
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Color unselectedColor = new Color(1f, 1f, 1f, 0.65f);
    [SerializeField] private Color selectedBgColor = new Color(0.22f, 0.25f, 0.30f, 0.72f);
    [SerializeField] private Color unselectedBgColor = new Color(0.10f, 0.12f, 0.15f, 0.55f);

    private int currentSelectedIndex = 0;

    private void Update()
    {
        // 選択中スロットのVisualコンテナだけを滑らかに上にずらす
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].visualContainer == null) continue;

            float targetY = (i == currentSelectedIndex) ? selectedOffsetY : 0f;
            Vector2 pos = slots[i].visualContainer.anchoredPosition;
            pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * moveSpeed);
            slots[i].visualContainer.anchoredPosition = pos;
        }
    }

    /// <summary>
    /// インベントリの全スロットの見た目を更新する
    /// </summary>
    public void Refresh(ToulBase[] touls, int selectedIndex)
    {
        currentSelectedIndex = selectedIndex;

        for (int i = 0; i < slots.Length; i++)
        {
            bool isSelected = (i == selectedIndex);

            // 1. 選択中スロットのみ白い枠線を表示
            if (slots[i].frameImage != null)
            {
                slots[i].frameImage.gameObject.SetActive(isSelected);
                slots[i].frameImage.enabled = isSelected;
            }

            // 2. 背景の濃さ切り替え
            if (slots[i].backgroundImage != null)
            {
                slots[i].backgroundImage.color = isSelected ? selectedBgColor : unselectedBgColor;
            }

            // 3. 数字の明るさ切り替え
            if (slots[i].numberText != null)
            {
                slots[i].numberText.text = (i + 1).ToString();
                slots[i].numberText.color = isSelected ? selectedColor : unselectedColor;
            }

            // 4. アイコン画像の更新
            if (slots[i].iconImage != null)
            {
                ToulBase toul = (touls != null && i < touls.Length) ? touls[i] : null;
                Sprite icon = (toul != null) ? toul.GetItemIcon() : null;
                bool isFist = (toul != null && toul.GetToulType() == ToulType.Fist);

                if (icon != null && !(hideFistIcon && isFist))
                {
                    slots[i].iconImage.gameObject.SetActive(true);
                    slots[i].iconImage.enabled = true;
                    slots[i].iconImage.sprite = icon;
                    slots[i].iconImage.color = isSelected ? selectedColor : unselectedColor;
                }
                else
                {
                    slots[i].iconImage.enabled = false;
                }
            }
        }
    }
}