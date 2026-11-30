using System;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public struct LureStack
{
    public string lureID_;
    public int num_;
}

public class LureInventory : MonoBehaviour
{
    [SerializeField] private LureStack[] lures_;
    private int currentLureStack_ = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentLureStack_++;
            if(currentLureStack_ >= lures_.Length)
            {
                currentLureStack_ = 0;
            }
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (currentLureStack_ <= 0)
            {
                currentLureStack_ = lures_.Length;
            }
            currentLureStack_--;
        }

    }

    public void AddLure(string lureID, int num)
    {
        for(int i = 0;i < lures_.Length; i++)
        {
            if(lureID == lures_[i].lureID_)
            {
                lures_[i].num_ += num;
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
        return lures_[currentLureStack_];
    }
}
