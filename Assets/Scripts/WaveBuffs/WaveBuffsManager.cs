using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class WaveBuffsManager : MonoBehaviour
{
   [SerializeField] GameObject WaveBuffsUI;
   [SerializeField] GameObject WaveBuffsCardPrefab;

   [SerializeField] Transform wavePositionOne;
   [SerializeField] Transform wavePositionTwo;
   [SerializeField] Transform wavePositionThree;

   [SerializeField] List<WaveBuffs> deck;

   GameObject cardOne, cardTwo, cardThree;

   List<WaveBuffs> AlreadySelectedBuffs = new List<WaveBuffs>();

   bool isChoosing;
   void OnEnable(){WaveSpawner.OnWaveCompleted += ShowBuffs;}
   void OnDisable(){WaveSpawner.OnWaveCompleted -= ShowBuffs;}

   void Start ()
    {
        WaveBuffsUI.SetActive(false);
    }

    void Update()
    {
        if (!isChoosing) return;
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;
        Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        GameObject[] cards = {cardOne, cardTwo, cardThree};

        foreach (GameObject card in cards)
        {
            if (card == null) continue;

            Buffs buffCard = card.GetComponent<Buffs>();
            if (buffCard.IsClicked(worldPosition))
            {
                SelectBuff(buffCard.BuffInfo);
                return;
            
            }


        }
    }

    void ShowBuffs()
    {
        if (!RandomizeDeck()) return;
        WaveBuffsUI.SetActive(true);
        Time.timeScale = 0f;
        isChoosing = true;

    }

    void SelectBuff (WaveBuffs buff)
    {
        AlreadySelectedBuffs.Add(buff);
        if  (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.ApplyBuff(buff);
        }
        HideBuffs();
    }

    void HideBuffs()
    {
        if(cardOne != null) Destroy(cardOne);
        if(cardTwo != null) Destroy(cardTwo);
        if(cardThree != null) Destroy(cardThree);

        WaveBuffsUI.SetActive(false);
        Time.timeScale = 1f;
        isChoosing = false;
    }


   
   
   public static WaveBuffsManager Instance;

  

   bool RandomizeDeck()
    {
        if(cardOne != null) Destroy(cardOne);
        if(cardTwo != null) Destroy(cardTwo);
        if(cardThree != null) Destroy(cardThree);

        List<WaveBuffs> RandomizedBuffs = new List<WaveBuffs>();
        List<WaveBuffs> availableBuffs = new List<WaveBuffs>(deck);
        availableBuffs.RemoveAll(card => 
            card.IsUnique &&  AlreadySelectedBuffs.Contains(card)
            || card.UnlockWave > GameManager.Instance.GetWaveNumber()

        
        );

        if (availableBuffs.Count < 3)
        {
            Debug.Log("Not enough unique buffs available to select 3 cards.");
            return false;
        }

        while (RandomizedBuffs.Count < 3)
        {
            int index = Random.Range (0, availableBuffs.Count);
            RandomizedBuffs.Add(availableBuffs[index]);
            availableBuffs.RemoveAt(index);

        }

         cardOne = InstantiateCard(RandomizedBuffs [0], wavePositionOne);
         cardTwo = InstantiateCard(RandomizedBuffs [1], wavePositionTwo);
         cardThree = InstantiateCard(RandomizedBuffs [2], wavePositionThree);

         return true;

    } 

    GameObject InstantiateCard (WaveBuffs buff, Transform position)
    {
        GameObject BuffsGo = Instantiate(WaveBuffsCardPrefab, position.position, Quaternion.identity, position);
        Buffs BuffCard = BuffsGo.GetComponent<Buffs>();
        BuffCard.Setup(buff);
        return BuffsGo;

    }

}