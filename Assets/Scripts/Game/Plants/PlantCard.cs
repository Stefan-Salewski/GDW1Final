using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlantCard : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI cardText, costText;
    private float cooldown = 5, currentCooldown;
    private int cost;
    
    [SerializeField]
    private Sprite seedPacketArt;
    
    private bool canBuy, cooldownReady;
    //add sprite later
    [SerializeField ]
    private GameObject plantPrefab, hoverPlantPrefab;
    
    

    public void Setup(PlantCardData data)
    {
        cost = data.sunCost;
        cooldown = data.cooldown;
        currentCooldown = data.initialCooldown;
        plantPrefab = data.prefab;
        seedPacketArt = data.icon;
        //data.icon use later
        //temp text rem ove later
        cardText.text = data.displayName;
    }

    public void Update()
    {
        //check the cooldown
        if (currentCooldown <= 0)
        {
            cooldownReady = true;
        }
        else
        {
            cooldownReady = false;
            currentCooldown -= Time.deltaTime;
        }
        //price check, turn text red when cant afford
        if (GameManager.Instance.getSun() >= cost)
        {
            canBuy = true;
        }
        else
        {
            canBuy = false;
        }

        //cooldown visuals
        
        //sun cost visuals
    }

    public void BuyPlant()
    {
        Debug.Log("BuyPlant");
        //if cooldown isnt ready or we dont have enough sun return
        if (!cooldownReady || !canBuy)
        {
            //todo play sound effect for unable to buy
            return;
        }
        //currentCooldown = cooldown;
        GameObject hoverPlant = Instantiate(hoverPlantPrefab);
        hoverPlant.GetComponent<HoverPlant>().Setup(seedPacketArt, this);
    }
    
    public void FinalizeBuy()
    {
        currentCooldown = cooldown;
        GameManager.Instance.changeSun(-cost);
        //todo remove the sun from the players sun bank
    }
    
}
