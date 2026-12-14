using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    Rigidbody rb_;
    [SerializeField] private GameObject eye_;
    [SerializeField] private GameObject inventory_;
    [SerializeField] private float moveSpeed_;
    [SerializeField] private float jumpPower_;
    private bool isGround = false;
    [SerializeField] private bool isFreeze = false;

    [Header("足音")]
    [SerializeField] private string walkSeName = "WalkSE";
    [SerializeField] private float stepInterval = 0.35f;
    private float stepTimer = 0f;

    [Header("着地音")]
    [SerializeField] private string landSeName = "LandSE";

    [Header("購入")]
    [SerializeField] private string SEName = "BuySE";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb_ = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        if (Input.GetKeyDown(KeyCode.F) && inventory_.GetComponent<Inventory>().IsFist())
        {
            int layerMask = ~(1 << LayerMask.NameToLayer("Attack"));
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 5.0f, layerMask))
            {
                if (hit.collider.gameObject.tag.Contains("Item_"))
                {
                    Inventory inventory = inventory_.GetComponent<Inventory>();

                    Transform item = hit.transform;

                    while(item.parent != null)
                    {
                        ToulBase toulBase = item.gameObject.GetComponent<ToulBase>();
                        if (toulBase)
                        {
                            inventory.GetItem(item.gameObject);
                            break;
                        }
                        else
                        {
                            item = item.parent;
                        }
                    }
                    
                }
                if (hit.collider.gameObject.tag.Contains("Boat"))
                {
                    Debug.Log("ボートに乗りたい");
                    BoatController boatController = hit.collider.gameObject.GetComponentInParent<BoatController>();
                    boatController.OnBoat(this);
                }
                if (hit.collider.gameObject.tag.Contains("Shop_"))
                {
                    ShopDisplayItem shop = hit.collider.gameObject.GetComponent<ShopDisplayItem>();
                    shop.BuyRequest(inventory_);

                    if (!string.IsNullOrEmpty(SEName))
                    {
                        SoundManager.Instance?.PlaySE(SEName);
                    }
                }
            }
        }
    }


    void Move()
    {
        if (isFreeze)
        {
            StopWalkSound();
            return;
        }

        float x = 0;
        float y = 0;

        if (Input.GetKey(KeyCode.A))
        {
            x--;
        }
        if (Input.GetKey(KeyCode.D))
        {
            x++;
        }
        if (Input.GetKey(KeyCode.W))
        {
            y++;
        }
        if (Input.GetKey(KeyCode.S))
        {
            y--;
        }

        Vector3 eRot = eye_.transform.rotation.eulerAngles;
        Quaternion rotation = Quaternion.Euler(0, eRot.y, 0);

        Vector3 movePower = Vector3.zero;
        Vector3 gravity = Vector3.zero;
        Vector3 jumpPower = Vector3.zero;

        movePower.x = x;
        movePower.z = y;
        movePower = rotation * movePower;
        movePower = movePower.normalized;
        movePower *= moveSpeed_;

        movePower.y = rb_.linearVelocity.y;

        rb_.linearVelocity = movePower;

        bool jumpedThisFrame = false;

        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            jumpPower.y = jumpPower_;
            rb_.AddForce(jumpPower);
            isGround = false;
            jumpedThisFrame = true;
            StopWalkSound();
            Debug.Log("ジャンプ");
        }


        if (!isGround && !jumpedThisFrame)
        {
            float radius = transform.localScale.z / 2;

            Vector3 bottom = transform.position;
            bottom.y -= transform.localScale.y;
            bottom.y += radius;

            Vector3 top = transform.position;
            top.y += transform.localScale.y;
            top.y -= radius;

            bool isHit = Physics.CapsuleCast(bottom, top, radius, Vector3.down, 0.15f);
            if (isHit)
            {
                isGround = true;
                Debug.Log("着地");
            }
        }

        HandleWalkSound(x != 0 || y != 0);

        gravity.y = 9.81f * Time.deltaTime * 2;
        rb_.AddForce(gravity);

    }

    private void HandleWalkSound(bool hasMoveInput)
    {
        bool isAirborneByVelocity = rb_ != null && Mathf.Abs(rb_.linearVelocity.y) > 1.0f;

        if (!hasMoveInput || !isGround || isAirborneByVelocity)
        {
            StopWalkSound();
            return;
        }

        if (stepTimer <= 0f)
        {
            SoundManager.Instance?.PlayWalk(walkSeName);
            stepTimer = stepInterval;
        }

        stepTimer -= Time.deltaTime;
    }

    private void StopWalkSound()
    {
        stepTimer = 0f;
        SoundManager.Instance?.StopWalk();
    }


    public void SetFreeze(bool freeze)
    {
        isFreeze = freeze;
        if (freeze)
        {
            StopWalkSound();
        }
    }
}
