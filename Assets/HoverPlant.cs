using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HoverPlant : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;
    private Image hoverPlantImage;

    private PlantCard creator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(screenPos);
        mouseWorldPos.z = 0;
        transform.position = mouseWorldPos;
    }

    // Update is called once per frame
    void Update()
    {
        //get mouse pos and convert it to world coordinates
        //keep z at 0 for a 2d game
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(screenPos);
        mouseWorldPos.z = 0;
        
        transform.position = mouseWorldPos;

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            
        }
    }

    public void Setup(Sprite _hoverPlantImage,  PlantCard _creator)
    {
        spriteRenderer.sprite = _hoverPlantImage;
        creator = _creator;
    }
}
