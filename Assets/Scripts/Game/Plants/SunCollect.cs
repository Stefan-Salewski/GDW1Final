using UnityEngine;
using UnityEngine.EventSystems;

public class SunCollect : MonoBehaviour, IPointerDownHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int sunValue;
    private Vector2 velocity;
    [SerializeField]
    private float groundHeight, xFlatSpeed;

    private Vector3 destination;

    [SerializeField]
    private float collectTime = 0.25f;

    private Vector3 collectVelocity;
    
    private bool collected = false, useGravity;
    public void Setup(float _xVelocity, float _yVelocity, float _groundHeight, int _value, bool gravity)
    {
        sunValue = _value;
        velocity.x = _xVelocity;
        velocity.y = _yVelocity;
        groundHeight = _groundHeight;
        useGravity = gravity;
    }
    void Start()
    {
        destination = GameManager.Instance.sunDestination.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //in pvz the sun starts fast and slows down near the destination in the ui,
        //this should mimic that
        if (collected)
        {
            Vector3 toTarget = destination - transform.position;

            float distance = toTarget.magnitude;

            //speed scales with distance
            float speed = distance * 8f;

            transform.Translate(toTarget.normalized * speed * Time.deltaTime, Space.World);

            if (distance < 0.3f)
            {
                GameManager.Instance.addSun(sunValue);
                Destroy(gameObject);
            }
        } else if (transform.position.y <= groundHeight)
        {
            velocity.y = 0;
            velocity.x = 0;
        } else 
        {
            transform.Translate(new Vector3(velocity.x, velocity.y, 0f) * Time.fixedDeltaTime);
            if (useGravity)
            {
                velocity.y -= 9.81f * Time.fixedDeltaTime;
            }
        }
        
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        collected = true;

        Vector3 toTarget = destination - transform.position;

        float speed = toTarget.magnitude / collectTime;

        collectVelocity = toTarget.normalized * speed;
    }
    
}
