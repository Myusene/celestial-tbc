using UnityEngine;

public class AutoFire : MonoBehaviour
{
    public GameObject BulletPrefab;
    public Transform Firepoint;
    public float firerate = 0.3f;
    float timer;


    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            timer = firerate;
            Instantiate(BulletPrefab, Firepoint.position, Quaternion.identity);
        }
        
    }
}
