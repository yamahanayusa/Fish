using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Lure : MonoBehaviour
{
    [Header("ルアー設定")]
    [SerializeField] private string lureID = "BossLure";

    [Header("エフェクト・着水設定")]
    [SerializeField] private GameObject splashEffectPrefab; // 水しぶきパーティクルのプレハブ
    [Tooltip("着水時にルアーが水面に沈む深さ（大きくすると深く沈む）")]
    [SerializeField] private float sinkOffset = 0.25f;

    [Header("ヒット確率設定")]
    [Tooltip("巻き取り中にフレームごとにヒットする確率（%）")]
    [Range(0.1f, 10f)]
    [SerializeField] private float biteChancePercent = 1.5f;

    [Header("回収判定距離")]
    [SerializeField] private float retrieveDistance = 1.0f;

    private bool isGroundedOrWater = false;
    private bool hasHit = false;
    private Rigidbody rb;
    private FishingRod fishingRod_;
    public string lureID;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // 島や船などの陸地（通常のCollider）に当たった場合
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) return;

        if (!isGroundedOrWater)
        {
            isGroundedOrWater = true;
            rb.isKinematic = true;

            if (fishingRod_ != null)
            {
                fishingRod_.OnLureLanded();
            }
        }
    }

    // 海面（Is Trigger = true の Water タグ）に触れた場合
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Water")) return;

        if (!isGroundedOrWater)
        {
            isGroundedOrWater = true;
            rb.isKinematic = true;

            // 水しぶきは「見た目の海面（Water PlaneのY座標）」に発生させる
            float visualWaterY = other.transform.position.y;
            Vector3 splashPos = new Vector3(transform.position.x, visualWaterY, transform.position.z);

            if (splashEffectPrefab != null)
            {
                Instantiate(splashEffectPrefab, splashPos, Quaternion.identity);
            }

            if (fishingRod_ != null)
            {
                fishingRod_.OnLureLanded();
            }
        }
    }

    /// <summary>
    /// マウス左長押しでプレイヤー方向へ手繰り寄せられる処理
    /// </summary>
    public void ReelTowards(Vector3 targetPosition, float step)
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);

        // 1. まだヒットしていない場合、一定確率でヒット判定
        if (!hasHit)
        {
            TryRollForBite();
        }

        // 2. 魚がヒットしていない状態で手元まで戻ったかチェック
        if (!hasHit)
        {
            float distance = Vector3.Distance(transform.position, targetPosition);
            if (distance <= retrieveDistance)
            {
                Debug.Log("【ルアー回収】ヒットせずに手元まで戻りました。");
                fishingRod_.OnLureRetrieved();
            }
        }
    }

    /// <summary>
    /// アタリの確率抽選
    /// </summary>
    private void TryRollForBite()
    {
        float roll = Random.Range(0f, 100f);
        if (roll < biteChancePercent)
        {
            hasHit = true;
            Debug.Log("【アタリ！】魚が食いつきました！");
            fishingRod_.OnFishHitAtPosition(transform.position, lureID);
        }
    }

    public void Initialize(FishingRod fishingRod, string ID)
    {
        fishingRod_ = fishingRod;
        lureID = ID;
    }
}