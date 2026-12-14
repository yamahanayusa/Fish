using UnityEngine;
using UnityEngine.UIElements;

public class Fist : MonoBehaviour
{
    [SerializeField] private GameObject fistPosition_;
    [SerializeField] private GameObject targetPosition_;

    [Header("PunchSE")]
    [SerializeField] private string swingSeName_ = "PunchSwingSE";
    [SerializeField] private string hitSeName_ = "PunchHitSE";

    private GameObject swingEffectPrefab_;
    private GameObject hitEffectPrefab_;
    private GameObject damagePopupPrefab_;
    private bool isUse_ = true;
    private bool moveState = false;
    private SphereCollider sphereCollider_;
    private int damege_ = 0;

    void Start()
    {
    }

    void Update()
    {
        if (isUse_)
        {
            if (moveState)
            {
                Vector3 moveDirection = targetPosition_.transform.position - fistPosition_.transform.position;
                Vector3 moveVol = moveDirection.normalized * 0.07f;
                transform.position += moveVol;

                Vector3 length = transform.position - targetPosition_.transform.position;
                if (length.magnitude <= 0.1f)
                {
                    moveState = false;

                    transform.position = targetPosition_.transform.position;
                    if (sphereCollider_)
                    {
                        Destroy(sphereCollider_);
                    }
                }
            }
            else
            {
                Vector3 moveDirection = fistPosition_.transform.position - targetPosition_.transform.position;
                Vector3 moveVol = moveDirection.normalized * 0.07f;
                transform.position += moveVol;

                Vector3 length = transform.position - fistPosition_.transform.position;
                if (length.magnitude <= 0.1f)
                {
                    moveState = true;
                    transform.position = fistPosition_.transform.position;
                    isUse_ = false;
                }
            }
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag.Contains("Fish_"))
        {
            if (collision.gameObject.layer == LayerMask.GetMask("Attack")) return;
            Health hp = collision.gameObject.GetComponent<Health>();

            if (hp)
            {
                hp.AddDamege(damege_);

                // 当たった場所の少し上にダメージ数値をポップアップ表示
                if (damagePopupPrefab_ != null)
                {
                    Vector3 popupPos = transform.position + Vector3.up * 0.25f;
                    GameObject popupObj = Instantiate(damagePopupPrefab_, popupPos, Quaternion.identity);
                    DamagePopup popup = popupObj.GetComponent<DamagePopup>();
                    if (popup != null)
                    {
                        popup.Setup(damege_);
                    }
                }
            }

            // 敵にヒットした瞬間のエフェクト生成
            if (hitEffectPrefab_ != null)
            {
                Instantiate(hitEffectPrefab_, transform.position, Quaternion.identity);
            }

            if (!string.IsNullOrEmpty(hitSeName_))
            {
                SoundManager.Instance?.PlaySE(hitSeName_);
            }

            moveState = false;
            Destroy(sphereCollider_);
        }
    }

    public bool IsUse()
    {
        return isUse_;
    }

    public void Use()
    {
        int layerMask = ~(1 << LayerMask.NameToLayer("Attack"));
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 3.0f, layerMask))
        {
            targetPosition_.transform.position = hit.point;
        }
        else
        {
            Vector3 targetPosition = Camera.main.transform.position;
            targetPosition += Camera.main.transform.forward * 3.0f;

            targetPosition_.transform.position = targetPosition;
        }

        // パンチを繰り出した瞬間のエフェクト生成
        if (swingEffectPrefab_ != null)
        {
            Vector3 spawnPos = fistPosition_ != null ? fistPosition_.transform.position : transform.position;
            Vector3 dir = (targetPosition_.transform.position - spawnPos).normalized;
            Quaternion rot = dir != Vector3.zero ? Quaternion.LookRotation(dir) : transform.rotation;
            Instantiate(swingEffectPrefab_, spawnPos, rot);
        }

        if (!string.IsNullOrEmpty(swingSeName_))
        {
            SoundManager.Instance?.PlaySE(swingSeName_);
        }

        sphereCollider_ = gameObject.AddComponent<SphereCollider>();

        sphereCollider_.isTrigger = true;
        sphereCollider_.radius = 0.3f;
        isUse_ = true;
    }

    public void SetDamege(int damege)
    {
        damege_ = damege;
    }

    public void SetEffects(GameObject swingEffect, GameObject hitEffect)
    {
        swingEffectPrefab_ = swingEffect;
        hitEffectPrefab_ = hitEffect;
    }
    public void SetDamagePopup(GameObject popupPrefab)
    {
        damagePopupPrefab_ = popupPrefab;
    }
}