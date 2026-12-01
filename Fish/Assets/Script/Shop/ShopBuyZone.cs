using UnityEngine;

public class ShopBuyZone : MonoBehaviour
{
    [Header("購入できる距離")]
    [SerializeField] private float interactDistance = 5.0f;

    [Header("商品見本のタグ")]
    [SerializeField] private string shopItemTag = "Item_Shop";

    private bool isPlayerInZone = false;

    private void Update()
    {
        if (!isPlayerInZone) return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            TryBuyLookingItem();
        }
    }

    private void TryBuyLookingItem()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider.gameObject.CompareTag(shopItemTag))
            {
                ShopDisplayItem displayItem = hit.collider.GetComponentInParent<ShopDisplayItem>();
                if (displayItem != null)
                {
                    displayItem.Purchase();
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = true;
            Debug.Log("ショップエリアに入りました");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = false;
            Debug.Log("ショップエリアから出ました");
        }
    }
}