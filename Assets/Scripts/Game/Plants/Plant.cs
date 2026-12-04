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
    [SerializeField]
    private int row;

    private Health health;
    private float regenCooldown = 5f, currentCooldown;

    [SerializeField] private SpriteRenderer sr;
    void Start()
    {
        //plants that slightly extend over their tile vertically are fine, but if one placed higher is instantiaed first,
        //the lower one draws under it, so we will set their order in the layer based on their y pos, i cant think of a better way
        currentCooldown = regenCooldown;
        sr.sortingOrder = Mathf.RoundToInt(transform.position.y * -1f);
        row = tileImOn.getRow();
        health = GetComponentInChildren<Health>();
        if (health == null)
        {
            health = GetComponent<Health>();
        }
    }

    void Update()
    {
        if (PowerUpManager.Instance.regenValue > 0)
        {
            currentCooldown -= Time.deltaTime;
            if (currentCooldown <= 0)
            {
                health.Heal(health.getMaxHealth() * PowerUpManager.Instance.regenValue);
                currentCooldown = regenCooldown;
            }
        }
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

    public void Death()
    {
        tileImOn.RemovePlant(this);
        Destroy(gameObject);
    }

    public int getRow()
    {
        return row;
    }
}
