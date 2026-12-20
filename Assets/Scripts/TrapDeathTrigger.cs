using UnityEngine;

public class TrapDeathTrigger : MonoBehaviour
{

    [SerializeField] private GameObject gameOverUI;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<GameOver>().OnGameOver();
        }
    }
}
