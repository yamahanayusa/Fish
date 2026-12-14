using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class FishItem : ToulBase
{
    [Header("データソース")]
    [SerializeField] private FishData fishData;

    void Start()
    {
        toulType_ = ToulType.Fish;
        if (fishData != null && fishData.icon != null)
        {
            itemIcon_ = fishData.icon;
        }
    }

    public override bool Use()

    {
        return Eat();
    }

    public override void ToulReset() { Initialize(fishData); }

    private bool Eat()

    {

        return true;

    }

    /// <summary>/// アイテムの初期化/// </summary>
    private void Initialize(FishData data)
    {

        fishData = data;
        if (fishData != null)
        {
            itemIcon_ = fishData.icon;
        }
    }

}