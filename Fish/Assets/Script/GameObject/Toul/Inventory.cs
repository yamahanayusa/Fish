using System;
using Unity.VisualScripting;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private GameObject testObject_;
    [SerializeField] private GameObject handBaseObject_;
    [SerializeField] private float throwPower_;
    [SerializeField] private InventoryUI inventoryUI_;
    private GameObject handObject_;
    private GameObject[] toulObjes_ = new GameObject[3];
    private ToulBase[] touls_ = new ToulBase[3];
    private ToulBase selectToul_;
    private int selectNum_ = 0;
    private float throwForce_ = 0;

    [Header("アイテム切り替え")]
    [SerializeField] private string SEName = "ItemChangeSE";
    private bool hasLandedOnce = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (inventoryUI_ == null)
        {
            GameObject panelObj = GameObject.Find("InventoryPanel");
            if (panelObj != null)
            {
                inventoryUI_ = panelObj.GetComponent<InventoryUI>();
            }
            if (inventoryUI_ == null)
            {
                inventoryUI_ = FindFirstObjectByType<InventoryUI>();
            }
        }
        handObject_ = Instantiate(handBaseObject_, transform);
        for (int i = 0; i < touls_.Length; i++)
        {
            toulObjes_[i] = handObject_;
            touls_[i] = toulObjes_[i].GetComponent<ToulBase>();
            toulObjes_[i].gameObject.SetActive(false);
        }
        selectToul_ = touls_[selectNum_];
        selectToul_.gameObject.SetActive(true);
        ChangeToul(1);
        NewToul(testObject_);
        ChangeToul(0);
        RefreshUI();
    }

    // Update is called once per frame
    void Update()
    {
        ChangeTest();
        if (selectToul_.GetToulType() != ToulType.Fist)
        {
            if (Input.GetKey(KeyCode.Q))
            {
                throwForce_ += Time.deltaTime;

                throwForce_ = Math.Min(1.0f, throwForce_);
            }
            else if (Input.GetKeyUp(KeyCode.Q))
            {
                ReleaseToul(selectToul_.gameObject);
            }
        }
        selectToul_.Use();
    }

    public bool IsFist()
    {
        return selectToul_.GetToulType() == ToulType.Fist;
    }

    public void GetItem(GameObject item)
    {
        if (selectToul_.GetToulType() == ToulType.Fist)
        {
            AddToul(item);
        }
    }

    public bool NewToul(GameObject obj)
    {
        GameObject gameObject = Instantiate(obj);
        AddToul(gameObject);

        gameObject.transform.localPosition = Vector3.zero;

        return false;
    }

    bool AddToul(GameObject obj)
    {
        if (touls_[selectNum_].GetToulType() == ToulType.Fist)
        {
            toulObjes_[selectNum_].SetActive(false);

            toulObjes_[selectNum_] = obj;
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.detectCollisions = false;
            }
            Collider[] cols = GetComponentsInChildren<Collider>();
            foreach (Collider col in cols)
            {
                col.enabled = false;
            }

            touls_[selectNum_] = toulObjes_[selectNum_].GetComponent<ToulBase>();
            selectToul_ = touls_[selectNum_];

            toulObjes_[selectNum_].transform.parent = transform;
            toulObjes_[selectNum_].transform.localPosition = Vector3.zero;
            toulObjes_[selectNum_].transform.localRotation = Quaternion.identity;

            SetHand(selectToul_);
            Debug.Log("アイテム取得");
            RefreshUI();
            return true;
        }
        return false;
    }

    void ReleaseToul(GameObject obj)
    {
        GameObject itemList = GameObject.Find("ItemList");
        obj.transform.parent = itemList.transform;

        toulObjes_[selectNum_] = handObject_;
        touls_[selectNum_] = handObject_.GetComponent<ToulBase>();
        selectToul_ = touls_[selectNum_];
        selectToul_.gameObject.SetActive(true);

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.detectCollisions = true;
        }

        Collider[] cols = GetComponentsInChildren<Collider>();
        foreach (Collider col in cols)
        {
            col.enabled = true;
        }

        Vector3 force = Camera.main.transform.forward * throwForce_ * throwPower_ * 10.0f;

        rb.AddForce(force, ForceMode.Impulse);

        ReleaseHand(obj.GetComponent<ToulBase>());
        RefreshUI();
    }

    void ChangeToul(int num)
    {
        if (touls_.Length <= num || num == selectNum_) return;
        selectToul_.ToulReset();
        ReleaseHand(selectToul_);
        selectToul_.gameObject.SetActive(false);

        selectToul_ = touls_[num];
        SetHand(selectToul_);
        selectToul_.gameObject.SetActive(true);
        selectNum_ = num;
        RefreshUI();

        if (!string.IsNullOrEmpty(SEName))
        {
            SoundManager.Instance?.PlaySE(SEName);
        }
        //Debug.Log("持ち物を");
        //Debug.Log(num);
        //Debug.Log("に変更");
    }

    private void RefreshUI()
    {
        if (inventoryUI_ != null)
        {
            inventoryUI_.Refresh(touls_, selectNum_);
        }
    }
    void SetHand(ToulBase obj)
    {
        Fists hand = handObject_.GetComponent<Fists>();
        if(obj.GetToulType() == ToulType.Fish)
        {
            obj.transform.parent = hand.GetRHandObject().transform;
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
        }
        else
        {
            hand.GetRHandObject().transform.parent = obj.GetRHand().transform;
            hand.GetRHandObject().transform.localPosition = Vector3.zero;
            hand.GetLHandObject().transform.parent = obj.GetLHand().transform;
            hand.GetLHandObject().transform.localPosition = Vector3.zero;
        }
    }

    void ReleaseHand(ToulBase obj)
    {
        Fists hand = handObject_.GetComponent<Fists>();

        if (obj.GetToulType() == ToulType.Fish)
        {
            GameObject itemList = GameObject.Find("ItemList");

            obj.transform.parent = itemList.transform;
        }
        hand.GetRHandObject().transform.parent = hand.GetRHand().transform;
        hand.GetRHandObject().transform.localPosition = Vector3.zero;
        hand.GetLHandObject().transform.parent = hand.GetLHand().transform;
        hand.GetLHandObject().transform.localPosition = Vector3.zero;
    }

    void ChangeTest()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ChangeToul(0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ChangeToul(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ChangeToul(2);
        }

    }

}
