using UnityEngine;

public class Entrance : MonoBehaviour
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
}
