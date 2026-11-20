using UnityEngine;
using UnityEngine.EventSystems;

public class SunCollect : MonoBehaviour, IPointerClickHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int sunValue;
    private Vector2 velocity;
    [SerializeField]
    private float groundHeight, xFlatSpeed;

    private Vector3 destination;

    private bool collected = false;
    public void Setup(float _xVelocity, float _yVelocity, float _groundHeight, int _value)
    {
        sunValue = _value;
        velocity.x = _xVelocity;
        velocity.y = _yVelocity;
        groundHeight = _groundHeight;
    }
    void Start()
    {
        destination = GameManager.Instance.sunDestination.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (collected)
        {
            while (Vector3.Distance(transform.position, destination) > 0.01f)
            {
                Debug.Log("f");
                transform.position = Vector3.MoveTowards(transform.position, destination, 0.00002f);
            }
            Destroy(gameObject);
        } else if (transform.position.y <= groundHeight)
        {
            velocity.y = 0;
            velocity.x = 0;
        } else 
        {
            transform.Translate(new Vector3(velocity.x, velocity.y, 0f) * Time.fixedDeltaTime);
            velocity.y -= 9.81f * Time.fixedDeltaTime;
        }
        
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.addSun(sunValue);
        collected = true;
        //Destroy(gameObject);
    }
    
}
