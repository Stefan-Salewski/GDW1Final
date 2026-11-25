using UnityEngine;

public class Zombie : MonoBehaviour
{
    
    public int Lane { get; private set; }

    public void Setup(int lane)
    {
        Lane = lane;
        LaneManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        if (LaneManager.Instance != null)
            LaneManager.Instance.Unregister(this);
    }
}
