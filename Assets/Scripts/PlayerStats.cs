
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    public static PlayerStats Instance {get; private set;}
   public float DamageMultiplier {get; private set;} = 1f;
   public float BulletSpeedMultiplier {get; private set;} = 1f;
   public float FireRateMultiplier {get; private set;} = 1f;

   Playerhealth health;

   [SerializeField] WaveBuffs testBuff;

   void Awake()
    {
        Instance = this;
        health = GetComponent<Playerhealth>();
    }

    void OnDestroy()
    {
        if (Instance == this ) Instance = null;

    }

    public void ApplyBuff(WaveBuffs buff)
    {
        switch (buff.effectType)
        {
            case CardEffect.DamageIncrease:
                DamageMultiplier += buff.effectValue / 100f;
                break;

            case CardEffect.BulletSpeedIncrease:
                BulletSpeedMultiplier += buff.effectValue / 100f;
                break;

            case CardEffect.FireRateIncrease:
                FireRateMultiplier += buff.effectValue / 100f;
                break;

            case CardEffect.HealthIncrease:
                health.IncreaseMaxHealth(Mathf.RoundToInt(buff.effectValue));
                break;
            
            default:
                Debug.LogWarning("PlayerStats: no code yet for" + buff.effectType);
                break;
        }
    }

    [ContextMenu ("Apply Test buff")]

    void ApplyTestBuff()
    {
        if (testBuff != null) ApplyBuff (testBuff);
    }

}
