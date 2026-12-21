using UnityEngine;
using TMPro;

public class Buffs : MonoBehaviour
{
    [SerializeField] SpriteRenderer buffRenderer;
    [SerializeField] TextMeshPro bufftextRenderer;

    private WaveBuffs buffInfo;

    public void Setup(WaveBuffs buff)
    {
        buffInfo = buff;
        buffRenderer.sprite = buff.cardImage;
        bufftextRenderer.text = buff.cardText;
    }
}
