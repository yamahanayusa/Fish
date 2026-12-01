using UnityEngine;

public class ShopDisplayItem : MonoBehaviour
{
    [Header("商品データ")]
    [SerializeField] private ShopItemData itemData;

    [Header("所持数（Prefab未設定のアイテム用）")]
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
    public void Purchase()
    {
        if (itemData == null)
        {
            Debug.LogWarning($"{gameObject.name} に ShopItemData が設定されていません。");
            return;
        }

        Wallet wallet = FindAnyObjectByType<Wallet>();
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

        // Item Prefab があれば出現させ、なければ所持数を増やす（スタック可）
        if (itemData.itemPrefab != null)
        {
            Vector3 pos = transform.position + Vector3.up * 0.3f;
            Quaternion rot = transform.rotation;

            Instantiate(itemData.itemPrefab, pos, rot);
            Debug.Log($"【購入成功】{itemData.itemName} を {itemData.price}G で購入し、出現させました！");
        }
        else
        {
            ownedCount++;
            Debug.Log($"【所持獲得】{itemData.itemName} を {itemData.price}G で購入！（所持数: {ownedCount}）");
        }
    }
}