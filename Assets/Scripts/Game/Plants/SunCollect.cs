using UnityEngine;
using UnityEngine.EventSystems;

public class SunCollect : MonoBehaviour, IPointerClickHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int sunValue;
    private Vector2 velocity;
    private float groundHeight;
    public void Setup(float _xVelocity, float _yVelocity, float _groundHeight, int _value)
    {
        sunValue = _value;
        velocity.x = _xVelocity;
        velocity.y = _yVelocity;
        groundHeight = _groundHeight;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (transform.position.y <= groundHeight)
        {
            velocity.y = 0;
            velocity.x = 0;
        }
        else
        {
            transform.Translate(velocity * Time.fixedDeltaTime);
            velocity.y -= 9.81f * Time.fixedDeltaTime;
        }
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.addSun(sunValue);
        Destroy(gameObject);
    }
    
}
