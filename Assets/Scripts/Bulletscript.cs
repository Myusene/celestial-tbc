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
        Enemy enemy = hitInfo.GetComponentInParent<Enemy>();
        if (enemy == null)
        {
            return;
        }

        Debug.Log("Enemy script found, dealing damage: " + damage);
        enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}
