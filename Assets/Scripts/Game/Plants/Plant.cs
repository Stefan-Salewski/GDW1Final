using UnityEngine;


//if we considered roof, would maybe have to split base into base water and base roof, since lily pads and pots are not interchangable
public enum PlantLayer
{
    Base,    //lily Pad (goes under normal plants in water)
    Main,    //peashooter, Sunflower, wallnut (standard plants)
    Cover   //pumpkin (goes over normal plants)
}

public class Plant : MonoBehaviour
{
    //when placed, how does this interact wtih other units
    [SerializeField]
    private PlantLayer plantLayer;

    private GridTile tileImOn;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public PlantLayer GetPlantLayer()
    {
        return plantLayer;
    }
    
    public GridTile GetTileImOn()
    {
        return tileImOn;
    }

    public void setTileImOn(GridTile tileImOn)
    {
        this.tileImOn = tileImOn;
    }
}
