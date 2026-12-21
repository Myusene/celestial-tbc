using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName = "WaveBuffs", menuName = "Scriptable Objects/WaveBuffs")]
public class WaveBuffs : ScriptableObject
{
    public Sprite cardImage;
    public string cardText;

    public CardEffect effectType;

    public float effectValue;

    public bool IsUnique;

    public int UnlockWave;

  


}

public enum CardEffect
{
  DamageIncrease,
  HealthIncrease,
  FireRateIncrease,
  BulletSpeedIncrease,
  BulletsPerShotIncrease,
  
}
