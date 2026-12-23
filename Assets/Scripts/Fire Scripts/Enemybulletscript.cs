using UnityEngine;

public class Enemybulletscript : MonoBehaviour
{
    public float speed = 14f;
    public int damage = 20;

    void Start()
{
    Destroy(gameObject, 5f);
}

    void Update()
    {
       transform.Translate(Vector3.down * speed * Time.deltaTime ); 
    }

    

   public void OnTriggerEnter2D(Collider2D hitInfo)
    {
        Playerhealth player = hitInfo.GetComponentInParent<Playerhealth>();
        if (player == null)
        {
            return;
        }

        Debug.Log("Player script found, dealing damage: " + damage);
        player.TakeDamage(damage);
        Destroy(gameObject);
    }
}

    

