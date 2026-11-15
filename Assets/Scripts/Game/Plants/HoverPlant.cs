using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HoverPlant : MonoBehaviour
{
    //all this should do is move, no placement logic here its cosmetic
    [SerializeField]
    private SpriteRenderer spriteRenderer;
    private Image hoverPlantImage;
    
    public void Setup(Sprite _hoverPlantImage,  PlantCard _creator)
    {
        spriteRenderer.sprite = _hoverPlantImage;
    }
}
