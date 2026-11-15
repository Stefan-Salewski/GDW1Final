using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlantCard : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI cardText, costText;
    private float cooldown, currentCooldown;
    private int cost, index;
    
    [SerializeField]
    private Sprite seedPacketArt;
    
    private bool canBuy, cooldownReady;
    //add sprite later
    [SerializeField ]
    private GameObject plantPrefab, hoverPlantPrefab;

    [SerializeField]
    private Slider cooldownSlider;

    [SerializeField]
    private GameObject cantAffordTint;

    public void Setup(PlantCardData data, int _index)
    {
        index = _index;
        cost = data.sunCost;
        cooldown = data.cooldown;
        currentCooldown = data.initialCooldown;
        plantPrefab = data.prefab;
        seedPacketArt = data.icon;
        //data.icon use later
        //temp text rem ove later
        cardText.text = data.displayName;
        cooldownSlider.maxValue = data.cooldown;
        cooldownSlider.value = data.initialCooldown;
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
            cantAffordTint.SetActive(true);
            cooldownReady = false;
            currentCooldown -= Time.deltaTime;
        }
        //price check, turn text red when cant afford
        if (GameManager.Instance.getSun() >= cost)
        {
            if (cooldownReady)
            {
                cantAffordTint.SetActive(false);
            }
            canBuy = true;
        }
        else
        {
            cantAffordTint.SetActive(true);
            canBuy = false;
        }

        //cooldown visuals
        cooldownSlider.value = currentCooldown;
        
        //sun cost visuals
    }

    public void BuyPlant()
    {
        //if cooldown isnt ready or we dont have enough sun return
        if (!cooldownReady || !canBuy)
        {
            //todo play sound effect for unable to buy
            return;
        }
        //if a plant is already selected and we click any plant button again, it should be deleted
        if (SeedPacketManager.Instance.GetHoverPlantInstance() != null)
        {
            SeedPacketManager.Instance.DeleteHoverPlant();
            return;
        }
        Debug.Log("BuyPlant");
        //currentCooldown = cooldown;
        GameObject hoverPlant = Instantiate(hoverPlantPrefab);
        hoverPlant.GetComponent<HoverPlant>().Setup(seedPacketArt, this);
        SeedPacketManager.Instance.SetHoverPlant(hoverPlant, index);
    }
    
    public void FinalizeBuy()
    {
        cantAffordTint.SetActive(false);
        Debug.Log("FinalizeBuy");
        currentCooldown = cooldown;
        GameManager.Instance.removeSun(cost);
    }
}
