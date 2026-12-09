using UnityEngine;

public class Bulletscript : MonoBehaviour
{
    public float speed = 14f;
    public int damage = 100;

    
    void Update()
    {
       transform.Translate(Vector3.up * speed * Time.deltaTime ); 
    }

    

   public void OnTriggerEnter2D(Collider2D hitInfo)
    {
       Debug.Log(hitInfo.name);

       Enemy enemy = hitInfo.GetComponent<Enemy>();

       if (enemy != null)
       {
        Debug.Log("Enemy script found, dealing damage: " + damage);


         enemy.TakeDamage(damage);
       }

       else
       {
        Debug.Log("No Enemy script found on the hit object.");
       }

       Destroy(gameObject);
    }
}
