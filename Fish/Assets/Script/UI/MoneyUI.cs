using UnityEngine;
using TMPro;

public class MoneyUI : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private TextMeshProUGUI moneyText;

    [Header("色・演出設定")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color increaseColor = new Color(0.4f, 1f, 0.5f, 1f);
    [SerializeField] private Color decreaseColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float colorRecoverSpeed = 6f;

    private Wallet targetWallet;
    private int displayedMoney = -1;

    private void Update()
    {
        // 動的生成されるPlayer等のWalletを未取得の間だけ自動検索
        if (targetWallet == null)
        {
            targetWallet = FindFirstObjectByType<Wallet>();
            if (targetWallet != null)
            {
                targetWallet.OnGoldChanged += UpdateMoneyDisplay;
                UpdateMoneyDisplay(targetWallet.GetWallet());
            }
            return;
        }

        // Inspector上でcurrentGoldを直接書き換えた場合にも追従させる
        int latestGold = targetWallet.GetWallet();
        if (latestGold != displayedMoney)
        {
            UpdateMoneyDisplay(latestGold);
        }

        if (moneyText != null)
        {
            moneyText.color = Color.Lerp(moneyText.color, normalColor, Time.deltaTime * colorRecoverSpeed);
        }
    }

    private void OnDestroy()
    {
        if (targetWallet != null)
        {
            targetWallet.OnGoldChanged -= UpdateMoneyDisplay;
        }
    }

    private void UpdateMoneyDisplay(int newAmount)
    {
        if (moneyText == null) return;

        if (displayedMoney >= 0)
        {
            if (newAmount > displayedMoney)
            {
                moneyText.color = increaseColor;
            }
            else if (newAmount < displayedMoney)
            {
                moneyText.color = decreaseColor;
            }
        }

        displayedMoney = newAmount;
        moneyText.text = $"${newAmount}";
    }
}