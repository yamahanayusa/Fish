using UnityEngine;
using static ShopItemData;

public class ShopDisplayItem : MonoBehaviour
{
    [Header("商品データ")]
    [SerializeField] private ShopItemData itemData;

    [Header("獲得個数")]
    [SerializeField] private int ownedCount = 0;

    public ShopItemData ItemData
    {
        get { return itemData; }
    }

    public int OwnedCount
    {
        get { return ownedCount; }
    }

    /// <summary>
    /// プレイヤーがこの陳列品を購入したときの処理
    /// </summary>
    public void BuyRequest(GameObject inventory)
    {
        if (itemData == null)
        {
            Debug.LogWarning($"{gameObject.name} に ShopItemData が設定されていません。");
            return;
        }

        Wallet wallet = inventory.GetComponent<Wallet>();
        if (wallet == null)
        {
            Debug.LogWarning("Wallet が見つかりません。");
            return;
        }

        // お金が足りていれば支払う
        if (!wallet.SpendGold(itemData.price))
        {
            Debug.Log($"【購入失敗】{itemData.itemName} を買うには {itemData.price}G 必要です。");
            return;
        }

        if(itemData.category == ItemCategory.Lure)
        {
            LureInventory lureInventory = inventory.GetComponent<LureInventory>();
            lureInventory.AddLure(itemData.itemName, ownedCount);
        }
        else if(itemData.category == ItemCategory.Weapon)
        {
            Inventory itemInventory = inventory.GetComponent<Inventory>();
            itemInventory.NewToul(itemData.itemPrefab);
        }
    }
}