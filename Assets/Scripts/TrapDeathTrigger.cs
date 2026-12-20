using UnityEngine;

public class TrapDeathTrigger : MonoBehaviour
{

    [SerializeField] private GameObject gameOverUI;
    public AudioSource loseReasonAudio;



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<GameOver>().OnGameOver();
            loseReasonAudio.Play();
        }
    }
}
