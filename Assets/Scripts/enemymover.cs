using UnityEngine;

public class enemymover : MonoBehaviour
{
    public float speed = 2f;

    public Vector2 direction = new Vector2(1, 0);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      transform.Translate(direction.normalized * speed * Time.deltaTime, Space.World);

    }
    public void bounceX()
    {
        direction.x = -direction.x;
    }
    public void bounceY()
    {
        direction.y = -direction.y;
    }
}
