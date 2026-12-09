using UnityEngine;

public class Bulletscript : MonoBehaviour
{
    public float speed = 14f;
    public int damage = 40;

    
    void Update()
    {
       transform.Translate(Vector3.up * speed * Time.deltaTime ); 
    }

    

   public void OnTriggerEnter2D(Collider2D hitInfo)
    {
       debug.Log(hitInfo.name);
       Enemy enemy = hitInfo.GetComponent<Enemy>();

       if (enemy != null)
       {
           enemy.TakeDamage(damage);
       }

       Destroy(gameObject);
    }
}
