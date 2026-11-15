using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SeedPacketManager : MonoBehaviour
{
    //there should only ever be 1
    public static SeedPacketManager Instance { get; private set; }
    //manually set for testing
    [SerializeField]
    private List<PlantCardData> plantCardData;

    [SerializeField] 
    private List<PlantCard> plantCards;
    //instantiation stuff
    [SerializeField]
    private GameObject plantCardTemplate;
    [SerializeField]
    private Transform seedPackHolderTransform;

    private GameObject hoverPlantInstance = null;

    private int selectedPlant;
    
    [SerializeField]
    private GameObject ghostPlantPrefab, ghostInstance;
    private SpriteRenderer ghostPlantSpriteRenderer;
    //placement stuff
    private Collider2D hitTile;
    [SerializeField] private LayerMask tileLayer;

    void Start()
    {
        Instance = this;
        Setup();
        ghostInstance = Instantiate(ghostPlantPrefab);
        ghostPlantSpriteRenderer =  ghostInstance.GetComponent<SpriteRenderer>();
        ghostInstance.SetActive(false);
    }
    //create the seed packs the player uses to place plants from the data provided
    public void Setup()
    {
        for (int i = 0; i < plantCardData.Count; i++)
        {
            Debug.Log("t");
            GameObject currentPlantCard = Instantiate(plantCardTemplate, seedPackHolderTransform);
            currentPlantCard.GetComponent<PlantCard>().Setup(plantCardData[i], i);
            plantCards.Add(currentPlantCard.GetComponent<PlantCard>());
            
        }
        //we make a ghost instance and turn it off, it has no code its only a visual
        
    }

    void Update()
    {
        //check what tile we are hovering over and make the ghost preview
        //create the plant when we click
        if (hoverPlantInstance != null)
        {
            //get the mouses world pos
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(screenPos);
            mouseWorldPos.z = 0;
            hoverPlantInstance.transform.position = mouseWorldPos;
        
            //find what tile the mosue is over
            hitTile = Physics2D.OverlapPoint(mouseWorldPos, tileLayer);
            if (hitTile != null)
            {
                //the ghost instance is that 50% opacity preview of the plant on the hovered tile
                //change its position and image before we set it active again
                ghostInstance.transform.position = new Vector3(hitTile.transform.position.x, hitTile.transform.position.y, 0);
                ghostInstance.SetActive(true);
                ghostPlantSpriteRenderer.sprite = plantCardData[selectedPlant].icon;
                
                //right click to cancel placement
                if (Mouse.current.rightButton.wasPressedThisFrame)
                {
                    DeleteHoverPlant();
                }

                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    Instantiate(plantCardData[selectedPlant].prefab, new Vector3(hitTile.transform.position.x, hitTile.transform.position.y, 0),  Quaternion.identity);
                    plantCards[selectedPlant].FinalizeBuy();
                    DeleteHoverPlant();
                }
                
            }
            else
            {
                ghostInstance.SetActive(false);
            }
        }
        else
        {
            ghostInstance.SetActive(false);
        }
    }
    
    public GameObject GetHoverPlantInstance()
    {
        return hoverPlantInstance;
    }
    
    public void SetHoverPlant(GameObject _instance, int index)
    {
        hoverPlantInstance = _instance;
        selectedPlant = index;
        ghostPlantSpriteRenderer.sprite = plantCardData[selectedPlant].icon;
    }
    
    public void DeleteHoverPlant()
    {
        Debug.Log("delete hover plant");
        Destroy(hoverPlantInstance);
        selectedPlant = -1;
    }
}
