using UnityEngine;

public class screenbound : MonoBehaviour
{
    public float padding = 0.5f;

    public bool bounce = false;
    Camera cam;
    enemymover mover;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;

        mover = GetComponent<enemymover>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
       Vector3 min = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane)); 
       Vector3 max = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));
       
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, min.x + padding, max.x - padding);
        pos.y = Mathf.Clamp(pos.y, min.y + padding, max.y - padding);
        transform.position = pos;

        if (bounce)
        {
            if (pos.x <= min.x + padding || pos.x >= max.x - padding)
            {
                mover.bounceX();
            }
            if (pos.y <= min.y + padding || pos.y >= max.y - padding)
            {
                mover.bounceY();
            }
        }
    }
}
