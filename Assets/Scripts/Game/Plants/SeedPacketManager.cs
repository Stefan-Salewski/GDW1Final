using UnityEngine;

public class SeedPacketManager : MonoBehaviour
{
    //there should only ever be 1
    public static SeedPacketManager Instance { get; private set; }
    //manually set for testing
    [SerializeField]
    private PlantCardData[] plantCardData;

    //instantiation stuff
    [SerializeField]
    private GameObject plantCardTemplate;
    [SerializeField]
    private Transform seedPackHolderTransform;

    private GameObject hoverPlantInstance = null;


    void Start()
    {
        Instance = this;
        Setup();
    }
    //create the seed packs the player uses to place plants from the data provided
    public void Setup()
    {
        for (int i = 0; i < plantCardData.Length; i++)
        {
            Debug.Log("t");
            GameObject currentPlantCard = Instantiate(plantCardTemplate, seedPackHolderTransform);
            currentPlantCard.GetComponent<PlantCard>().Setup(plantCardData[i]);
        }
    }

    public void SetHoverPlantInstance(GameObject _instance)
    {
        hoverPlantInstance = _instance;
    }

    public GameObject GetHoverPlantInstance()
    {
        return hoverPlantInstance;
    }
}
