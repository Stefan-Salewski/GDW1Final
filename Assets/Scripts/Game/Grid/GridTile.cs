using UnityEngine;

public class GridTile : MonoBehaviour
{
    [SerializeField]
    private bool plantable = true;
    [SerializeField]
    private int row, column;

    public bool getPlantableStatus()
    {
        return plantable;
    }

    public void setPlantableStatus(bool status)
    {
        plantable = status;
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
