using System;
using Unity.Mathematics;
using UnityEngine;

[System.Serializable]
public struct LureStack
{
    public string lureID_;
    public int num_;
    public Sprite icon_; // UI表示用のルアーアイコン
}

public class LureInventory : MonoBehaviour
{
    [Header("所持ルアー一覧（要素を増やすだけで追加可能）")]
    [SerializeField] private LureStack[] lures_;

    [Header("切り替え演出設定")]
    [SerializeField] private GameObject changeEffectPrefab_;
    [Tooltip("エフェクトを出す基準位置（未設定時はプレイヤー目の前・竿先付近に出現）")]
    [SerializeField] private Transform effectSpawnPoint_;

    private int currentLureStack_ = 0;
    private LureInventoryUI lureUI_;

    void Start()
    {
        // 動的生成されるプレイヤーからシーン上の LureInventoryUI を自動取得
        if (lureUI_ == null)
        {
            GameObject slotObj = GameObject.Find("LureSlot");
            if (slotObj != null)
            {
                lureUI_ = slotObj.GetComponent<LureInventoryUI>();
            }
            if (lureUI_ == null)
            {
                lureUI_ = FindFirstObjectByType<LureInventoryUI>();
            }
        }

        RefreshUI(false);
    }

    void Update()
    {
        // Bキーで次のルアーへ切り替え
        if (Input.GetKeyDown(KeyCode.B))
        {
            SwitchNextLure();
        }
    }

    /// <summary>
    /// 次のルアーへ順番に切り替える（ルアーが何種類に増えても循環）
    /// </summary>
    public void SwitchNextLure()
    {
        if (lures_ == null || lures_.Length == 0) return;

        currentLureStack_ = (currentLureStack_ + 1) % lures_.Length;

        PlayChangeEffect();
        RefreshUI(true);
        Debug.Log($"【ルアー切替】{lures_[currentLureStack_].lureID_}（残り {lures_[currentLureStack_].num_} 個）");
    }

    private void PlayChangeEffect()
    {
        if (changeEffectPrefab_ == null) return;

        Vector3 spawnPos;
        if (effectSpawnPoint_ != null)
        {
            spawnPos = effectSpawnPoint_.position;
        }
        else if (Camera.main != null)
        {
            // 未設定時は視線の少し先（釣り竿の先端付近）に発生させる
            spawnPos = Camera.main.transform.position + Camera.main.transform.forward * 1.4f - Camera.main.transform.up * 0.1f;
        }
        else
        {
            spawnPos = transform.position + transform.forward * 1.2f + Vector3.up * 1.2f;
        }

        Instantiate(changeEffectPrefab_, spawnPos, Quaternion.identity);
    }

    private void RefreshUI(bool isSwitched)
    {
        if (lureUI_ != null && lures_ != null && lures_.Length > 0)
        {
            lureUI_.Refresh(lures_[currentLureStack_], isSwitched);
        }
    }

    public void AddLure(string lureID, int num)
    {
        for (int i = 0; i < lures_.Length; i++)
        {
            if (lureID == lures_[i].lureID_)
            {
                lures_[i].num_ += num;
                RefreshUI(false);
                return;
            }
        }
    }

    public void SubtractedLure(string lureID)
    {
        for (int i = 0; i < lures_.Length; i++)
        {
            if (lureID == lures_[i].lureID_)
            {
                lures_[i].num_--;
                lures_[i].num_ = math.max(0, lures_[i].num_);
                RefreshUI(false);
                return;
            }
        }
    }

    public LureStack GetLureStack(string lureID)
    {
        for (int i = 0; i < lures_.Length; i++)
        {
            if (lureID == lures_[i].lureID_)
            {
                return lures_[i];
            }
        }

        return new LureStack();
    }

    public LureStack GetCurrentLureStack()
    {
        if (lures_ == null || lures_.Length == 0) return new LureStack();
        return lures_[currentLureStack_];
    }
}