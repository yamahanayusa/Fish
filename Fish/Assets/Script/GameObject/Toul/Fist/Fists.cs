using System;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class Fists : ToulBase
{
    [SerializeField] private GameObject rHandObject_;
    [SerializeField] private GameObject lHandObject_;
    [SerializeField] private int damege_ = 0;

    [Header("エフェクト設定")]
    [Tooltip("パンチを繰り出した瞬間に発生するエフェクト")]
    [SerializeField] private GameObject swingEffectPrefab_;
    [Tooltip("敵（Fish_タグ）にヒットした瞬間に発生するエフェクト")]
    [SerializeField] private GameObject hitEffectPrefab_;
    [Tooltip("ダメージポップアップのプレハブ")]
    [SerializeField] private GameObject damagePopupPrefab_;

    private Fist[] fists_ = new Fist[2];
    private bool nextFists_;

    void Start()
    {
        toulType_ = ToulType.Fist;
        fists_[0] = rHand_.GetComponent<Fist>();
        fists_[0].SetDamege(damege_);
        fists_[0].SetEffects(swingEffectPrefab_, hitEffectPrefab_);
        fists_[0].SetDamagePopup(damagePopupPrefab_);

        fists_[1] = lHand_.GetComponent<Fist>();
        fists_[1].SetDamege(damege_);
        fists_[1].SetEffects(swingEffectPrefab_, hitEffectPrefab_);
        fists_[1].SetDamagePopup(damagePopupPrefab_);
    }

    void Update()
    {
    }

    public override bool Use()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (!fists_[nextFists_ ? 1 : 0].IsUse())
            {
                fists_[nextFists_ ? 1 : 0].Use();
                nextFists_ = !nextFists_;
                Debug.Log("パンチした");
                return true;
            }
        }
        return false;
    }

    public GameObject GetRHandObject() { return rHandObject_; }
    public GameObject GetLHandObject() { return lHandObject_; }
}