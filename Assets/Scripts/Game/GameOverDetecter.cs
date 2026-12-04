using UnityEngine;

public class GameOverDetecter : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            GameManager.Instance.GameOver();
        }
    }
}
