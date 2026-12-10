using UnityEngine;

public class Pathfollower : MonoBehaviour
{
    public Transform path;
    public float speed = 5f;
    int index = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = path.GetChild(0).position;
        index = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (index >= path.childCount) return;
        
         Vector3 target = path.GetChild(index).position;
         transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

         if (Vector3.Distance(transform.position, target) < 0.05f)
         {
            index++;
         }

         if (index >= path.childCount)
         {
            index = 0;
         }
        
    }
}
