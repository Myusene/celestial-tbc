using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;




public class Buffs : MonoBehaviour
{
    [SerializeField] SpriteRenderer buffRenderer;
    [SerializeField] TextMeshPro bufftextRenderer;

    private WaveBuffs buffInfo;
    public WaveBuffs BuffInfo => buffInfo;

    public void Setup(WaveBuffs buff)
    {
        buffInfo = buff;
        buffRenderer.sprite = buff.cardImage;
        bufftextRenderer.text = buff.cardText;
    }

    public bool IsClicked (Vector3 worldPoint)
    {
        Bounds cardBounds = new Bounds (transform.position, Vector3.zero);

        foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>())
        {
            cardBounds.Encapsulate(sprite.bounds);

        }

        worldPoint.z = cardBounds.center.z;
        return cardBounds.Contains(worldPoint);
    }

    private void OnMouseDown()
    {
        if (Mouse.current == null)
        {
            return;
        }

        Vector3 worldPoint = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (IsClicked(worldPoint))
        {
            WaveBuffsManager.Instance.SelectBuff(buffInfo);
        }
    }

}
