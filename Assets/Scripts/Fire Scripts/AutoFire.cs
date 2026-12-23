using UnityEngine;

public class AutoFire : MonoBehaviour
{
    public GameObject BulletPrefab;
    public Transform Firepoint;
    public float firerate = 0.3f;
    float timer;

    PlayerStats stats;

    void Awake()
    {
        stats = GetComponentInParent<PlayerStats>();

    }


    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            float fireRateMultiplier = stats != null ? stats.FireRateMultiplier : 1f;
            timer = firerate / fireRateMultiplier;

            GameObject bulletObject = Instantiate(BulletPrefab, Firepoint.position, Quaternion.identity);
        

        if (stats != null)
        {
            Bulletscript bullet = bulletObject.GetComponent<Bulletscript>();
            if (bullet != null)
            {
                bullet.damage = Mathf.RoundToInt(bullet.damage * stats.DamageMultiplier);
                bullet.speed *= stats.BulletSpeedMultiplier;
            }
        }
        }
        
    }
}
