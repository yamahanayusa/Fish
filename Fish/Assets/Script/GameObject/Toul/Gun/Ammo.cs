using UnityEngine;

public class Ammo : MonoBehaviour
{
    private float lifeCounter_ = 0; 
    private float lifeTime_ = 10;
    private int ammoDamege_ = 0;

    void Start()
    {
        
    }

    void Update()
    {
        lifeCounter_ += Time.deltaTime;
        if(lifeCounter_ > lifeTime_)
        {
            Destroy(gameObject);
        }

    }

    private void OnTriggerEnter(Collider collision)
    {
        Debug.Log("当たった");
        if (collision.gameObject.tag.Contains("Fish_"))
        {
            Health hp = collision.gameObject.GetComponent<Health>();

            if (hp)
            {
                Debug.Log("ダメージ与えた");
                hp.AddDamege(ammoDamege_);
            }
        }

        Destroy(gameObject);
    }

    public void SetAmmoDamege(int damege)
    {
        ammoDamege_ = damege;
    }
}
