using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

//roof not in consideration, so intention of doing plant pots
//probably wouldnt be hard to change this to work with it tho
public enum TileTerrain
{
    Normal,
    Water
}

public class GridTile : MonoBehaviour
{
    [SerializeField]
    private int row, column;
    
    public TileTerrain terrainType; //grass, water, roof
    
    //store a reference to each possible layer a plant can be on to check against
    private Plant basePlant;
    private Plant mainPlant;
    private Plant coverPlant;
    
    //all the cases
    //if the tile is water and all 3 plants tiles are empty, return true for base plants
    //if the tile is water and has a base plant(lilypad), return true for main and cover plants
    //if its a normal tile and empty, return true for main and cover plants
    //normal tile return true for main plants if main plant are empty false if not
    //normal tile return true for cover plants if cover plant is empty false if not
    public bool GetPlantableStatus(PlantLayer plantLayer)
    {
        if (terrainType == TileTerrain.Water)
        {
            switch (plantLayer)
            {
                case PlantLayer.Base:
                    // True only if all 3 slots are empty
                    return basePlant == null && mainPlant == null && coverPlant == null;

                case PlantLayer.Main:
                    // Requires a base plant (Lily Pad) and an empty main slot
                    return basePlant != null && mainPlant == null;

                case PlantLayer.Cover:
                    // Requires a base plant (Lily Pad) and an empty cover slot
                    return basePlant != null && coverPlant == null;

                default:
                    return false;
            }
        }
        else //normal tiles
        {
            switch (plantLayer)
            {
                case PlantLayer.Main:
                    return mainPlant == null;

                case PlantLayer.Cover:
                    return coverPlant == null;

                default:
                    return false;
            }
        }
    }

    public void PlacePlant(Plant plant)
    {
        
        switch (plant.GetPlantLayer())
        {
            case PlantLayer.Base:
                basePlant = plant;
                return;
            case PlantLayer.Main:
                mainPlant = plant;
                return;
            case PlantLayer.Cover:
                coverPlant = plant;
                return;
            default:
                //this should never happen
                Debug.LogError("NO PLANTLAYER DETECTED");
                return;
        }
    }
    
    public void RemovePlant(Plant plant)
    {
        switch (plant.GetPlantLayer())
        {
            case PlantLayer.Base:
                basePlant = null;
                return;
            case PlantLayer.Main:
                mainPlant = null;
                return;
            case PlantLayer.Cover:
                coverPlant = null;
                return;
            default:
                //this should never happen
                Debug.LogError("NO PLANTLAYER DETECTED");
                return;
        }
    }
    
    
    
    public int getRow()
    {
        return row;
    }
    
    public int getColumn()
    {
        return column;
    }
}


