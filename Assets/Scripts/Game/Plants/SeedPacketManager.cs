using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class SeedPacketManager : MonoBehaviour
{
    //there should only ever be 1
    public static SeedPacketManager Instance { get; private set; }
    //manually set for testing
    [Header("Seed Packet")]
    [SerializeField]
    private List<PlantCardData> plantCardData;
    [SerializeField] 
    private List<PlantCard> plantCards;
    [SerializeField]
    private GameObject plantCardTemplate;
    [SerializeField]
    private Transform seedPackHolderTransform;
    private Camera _mainCam;
    
    //instantiation stuff
    private bool shoveling = false, planting = false;

    
    private int selectedPlant;
    //The hover instance is the visual of the plant attatched to the mouse
    //the ghost is the see through preview that gets put on the tile you are hovering the plant over
    [Header("Placement")]
    [SerializeField]
    private GameObject hoverPlantInstance,hoverPlantPrefab;
    [SerializeField]
    private GameObject ghostPlantPrefab, ghostInstance;
    [SerializeField] 
    private LayerMask tileLayer;
    [SerializeField] 
    private LayerMask shovelLayer;
    private SpriteRenderer ghostPlantSpriteRenderer;
    //placement stuff
    private Collider2D hitTile, hitPlant;
    [SerializeField]
    private GameObject shovelHover, shovelHoverPrefab;

    [SerializeField] private AudioSource source;

    void Start()
    {
        //create all of our visuals for hovering and turn them off
        _mainCam = Camera.main;
        Instance = this;
        Setup();
        ghostInstance = Instantiate(ghostPlantPrefab);
        ghostPlantSpriteRenderer =  ghostInstance.GetComponent<SpriteRenderer>();
        ghostInstance.SetActive(false);
        shovelHover = Instantiate(shovelHoverPrefab);
        shovelHover.SetActive(false);
        hoverPlantInstance = Instantiate(hoverPlantPrefab);
        hoverPlantInstance.SetActive(false);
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
        //get the mouses world pos
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = _mainCam.ScreenToWorldPoint(screenPos);
        mouseWorldPos.z = 0;

        if (planting)
        {
            //right click to cancel placement
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                hoverPlantInstance.SetActive(false);
                planting = false;
            }
            
            hoverPlantInstance.transform.position = mouseWorldPos;
            
            //find what tile the mosue is over
            hitTile = Physics2D.OverlapPoint(mouseWorldPos, tileLayer);
            if (hitTile != null)
            {
                //get reference to the hovered tile and store it
                //check if we can plant there
                GridTile tile = hitTile.GetComponent<GridTile>();
                if (tile.GetPlantableStatus(plantCards[selectedPlant].GetPlantLayer()))
                {
                    //the ghost instance is that 50% opacity preview of the plant on the hovered tile
                    //change its position and image before we set it active again
                    ghostInstance.transform.position = new Vector3(hitTile.transform.position.x, hitTile.transform.position.y, 0);
                    ghostInstance.SetActive(true);

                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        GameObject plant = Instantiate(plantCardData[selectedPlant].prefab, new Vector3(hitTile.transform.position.x, hitTile.transform.position.y, 0),  Quaternion.identity);
                        Plant plantScript = plant.GetComponent<Plant>();
                        tile.PlacePlant(plantScript);
                        plantScript.setTileImOn(tile);
                        plantCards[selectedPlant].FinalizeBuy();
                        planting = false;
                        hoverPlantInstance.SetActive(false);
                    }
                }else
                {
                    ghostInstance.SetActive(false);
                }
            }
            else
            {
                ghostInstance.SetActive(false);
            }
            //SHOVEL LOGIC
        } else if (shoveling)
        {
            //cancel on right click
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                shoveling = false;
                shovelHover.SetActive(false);
            }
            //get mouse pos
            
            shovelHover.transform.position = mouseWorldPos;
            //on click, check if we are over a plant and if we are, tell the tile its on that we destroyed it then destroy it
            hitPlant = Physics2D.OverlapPoint(mouseWorldPos, shovelLayer);
            if (hitPlant != null)
            {
                hitPlant = Physics2D.OverlapPoint(mouseWorldPos, shovelLayer);
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    Plant plantScript = hitPlant.GetComponent<Plant>();
                    plantScript.GetTileImOn().RemovePlant(plantScript);
                    Destroy(hitPlant.gameObject);
                    source.PlayOneShot(source.clip);
                    shoveling = false;
                    shovelHover.SetActive(false);
                }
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
    
    //set the planting state only if we arent shoveling
    //if we are shoveling, we put the plant back and the plant needs to be clicked again
    public void SetHoverPlant(Sprite art, int index)
    {
        
        if (shoveling)
        {
            shoveling = false;
            shovelHover.SetActive(false);
            return;
        }
        hoverPlantInstance.GetComponent<SpriteRenderer>().sprite = art;
        selectedPlant = index;
        ghostPlantSpriteRenderer.sprite = plantCardData[selectedPlant].icon;
        hoverPlantInstance.SetActive(true);
        planting = true;
    }
    //set the shoveling state only if we arent shoveling
    //if we are planting, we put the plant back and the shovel needs to be clicked again
    public void SetShovel()
    {
        if (planting)
        {
            hoverPlantInstance.SetActive(false);
            planting = false;
            return;
        }
        shoveling = true;
        shovelHover.SetActive(true);
    }
}
