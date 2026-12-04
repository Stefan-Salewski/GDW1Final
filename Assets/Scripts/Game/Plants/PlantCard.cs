using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlantCard : MonoBehaviour, IPointerDownHandler
{
   
    private float cooldown, currentCooldown;
    private int cost, index;
    private bool canBuy, cooldownReady;
    //add sprite later
    [Header("Placement")]
    [SerializeField ]
    private GameObject plantPrefab, hoverPlantPrefab;
    [SerializeField]
    private PlantLayer plantLayer;
    [Header("Visuals")]
    [SerializeField]
    private Slider cooldownSlider;
    [SerializeField]
    private Sprite seedPacketArt;
    [SerializeField]
    private TextMeshProUGUI cardText, costText;
    [SerializeField]
    private GameObject cantAffordTint;

    [SerializeField] private Image plantImageOnCard;
    
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] sounds;

    public void Setup(PlantCardData data, int _index)
    {
        index = _index;
        cost = data.sunCost;
        cooldown = data.cooldown;
        currentCooldown = data.initialCooldown;
        plantPrefab = data.prefab;
        seedPacketArt = data.icon;
        plantLayer = data.plantLayer;
        //data.icon use later
        //temp text rem ove later
        //cardText.text = data.displayName;
        costText.text = cost.ToString();
        cooldownSlider.maxValue = data.cooldown;
        cooldownSlider.value = data.initialCooldown;
        plantImageOnCard.sprite = seedPacketArt;
        plantImageOnCard.gameObject.transform.localScale = data.imageCardScale;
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
        audioSource.PlayOneShot(sounds[0]);
        //if cooldown isnt ready or we dont have enough sun return
        if (!cooldownReady || !canBuy)
        {
            //todo play sound effect for unable to buy
            return;
        }
        Debug.Log("BuyPlant");
        //currentCooldown = cooldown;

        SeedPacketManager.Instance.SetHoverPlant(seedPacketArt, index);
    }
    
    public void FinalizeBuy()
    {
        cantAffordTint.SetActive(false);
        cooldownSlider.maxValue = cooldown - cooldown * PowerUpManager.Instance.CooldownBonus;
        currentCooldown = cooldown - cooldown * PowerUpManager.Instance.CooldownBonus;
        GameManager.Instance.removeSun(cost);
        audioSource.PlayOneShot(sounds[1]);
    }
    
    public PlantLayer GetPlantLayer()
    {
        return plantLayer;
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        BuyPlant();
    }
}
