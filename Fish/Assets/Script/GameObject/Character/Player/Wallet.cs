using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    [Header("Š‹à")]
    public int currentGold = 0;
    public event Action<int> OnGoldChanged;
    private void Start()
    {
        OnGoldChanged?.Invoke(currentGold);
    }
    public void AddGold(int amount)
    {
        currentGold += amount;
        OnGoldChanged?.Invoke(currentGold);
        Debug.Log($"Š‹à‚ª•Ï“®‚µ‚Ü‚µ‚½: +{amount}G (Œ»İ: {currentGold}G)");
    }

    public bool SpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            OnGoldChanged?.Invoke(currentGold);
            Debug.Log($"‚¨‹à‚ğx•¥‚¢‚Ü‚µ‚½: -{amount}G (c‚è: {currentGold}G)");
            return true;
        }
        Debug.Log("‚¨‹à‚ª‘«‚è‚Ü‚¹‚ñI");
        return false;
    }

    public int GetWallet()
    {
        return currentGold;
    }
}