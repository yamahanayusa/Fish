using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    [Header("アニメーション設定")]
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private float floatSpeed = 1.2f;     // 上昇する速さ
    [SerializeField] private float lifeTime = 0.7f;       // 消えるまでの秒数
    [SerializeField] private float randomSpread = 0.25f;  // 横方向のわずかな散らばり

    private float elapsed = 0f;
    private Vector3 moveDirection;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;

        // 連打したときに数字同士が完全に重ならないよう左右に少し散らす
        float offsetX = Random.Range(-randomSpread, randomSpread);
        moveDirection = new Vector3(offsetX, 1f, 0f).normalized;
    }

    /// <summary>
    /// ダメージ数値を設定して表示を開始する
    /// </summary>
    public void Setup(int damage)
    {
        if (damageText != null)
        {
            damageText.text = damage.ToString();
            damageText.alpha = 1f;
        }
    }

    private void Update()
    {
        // 常にカメラの正面を向く（ビルボード処理）
        if (mainCamera != null)
        {
            transform.rotation = mainCamera.transform.rotation;
        }

        // 上方向へ移動
        transform.position += moveDirection * floatSpeed * Time.deltaTime;

        // 後半で徐々に透明にして消す
        elapsed += Time.deltaTime;
        if (damageText != null && elapsed > lifeTime * 0.4f)
        {
            float fadeRatio = 1f - ((elapsed - lifeTime * 0.4f) / (lifeTime * 0.6f));
            damageText.alpha = Mathf.Clamp01(fadeRatio);
        }

        if (elapsed >= lifeTime)
        {
            Destroy(gameObject);
        }
    }
}