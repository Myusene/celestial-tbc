using UnityEngine;
using System.Collections.Generic;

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

   public static WaveBuffsManager Instance;

   void Awake()
    {
        Instance = this;
    }

   void Start()
   {
      RandomizeDeck();
   }

   void RandomizeDeck()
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
            return;
        }

        while (RandomizedBuffs.Count < 3)
        {
            WaveBuffs randomBuff = availableBuffs[Random.Range(0, availableBuffs.Count)];
            if (!RandomizedBuffs.Contains(randomBuff))
            {
                RandomizedBuffs.Add(randomBuff);
            }
        }

         cardOne = InstantiateCard(RandomizedBuffs [0], wavePositionOne);
         cardTwo = InstantiateCard(RandomizedBuffs [1], wavePositionTwo);
         cardThree = InstantiateCard(RandomizedBuffs [2], wavePositionThree);

    } 

    GameObject InstantiateCard (WaveBuffs buff, Transform position)
    {
        GameObject BuffsGo = Instantiate(WaveBuffsCardPrefab, position.position, Quaternion.identity, position);
        Buffs BuffCard = BuffsGo.GetComponent<Buffs>();
        BuffCard.Setup(buff);
        return BuffsGo;

    }

    public void SelectBuff(WaveBuffs selectedBuff)
    {
        if (AlreadySelectedBuffs.Contains(selectedBuff))
        {
            AlreadySelectedBuffs.Add(selectedBuff);
        }

        GameManager.Instance.ChangeState(GameManager.GameState.Playing);
    }

    public void ShowBuffSelection()
    {
         WaveBuffsUI.SetActive(true);
    }

    public void HideBuffSelection()
    {
        WaveBuffsUI.SetActive(false);
    }

    void OnEnable()
    {
        WaveSpawner.OnWaveCompleted += ShowBuffSelection;
    }

    void OnDisable()
    {
        WaveSpawner.OnWaveCompleted -= ShowBuffSelection;
    }
}
