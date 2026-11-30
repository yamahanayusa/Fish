using UnityEngine;

[CreateAssetMenu(fileName = "NewShopItemData", menuName = "Shop/Shop Item Data")]
public class ShopItemData : ScriptableObject
{
    public enum ItemCategory
    {
        Rod,
        Lure,
        Weapon,
        Other
    }

    [Header("基本情報")]
    [Tooltip("商品名")]
    public string itemName = "新しい商品";

    [Tooltip("商品の種類")]
    public ItemCategory category = ItemCategory.Other;

    [Tooltip("購入価格")]
    public int price = 100;

    [Header("購入時に生成するアイテム")]
    [Tooltip("購入後にスポーンさせる本物のPrefab")]
    public GameObject itemPrefab;
}