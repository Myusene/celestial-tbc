using UnityEngine;

public class Bulletscript : MonoBehaviour
{
    public float speed = 14f;
    

    
    void Update()
    {
       transform.Translate(Vector3.up * speed * Time.deltaTime ); 
    }

    void onBecomeInvisible()
    {
        Destroy(gameObject);
    }
}
