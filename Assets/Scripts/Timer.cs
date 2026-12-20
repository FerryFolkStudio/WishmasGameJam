using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{

    [SerializeField] private float gameTime = 120.0f;

    [SerializeField] private GameObject gameOverUI;

    [SerializeField] private TMP_Text timerUI;


    void Start()
    {
    }

    void Update()
    {
        gameTime -= Time.deltaTime;
        if (timerUI != null)
        {
            timerUI.text = Mathf.Ceil(gameTime).ToString();
        }

        if (gameTime <= 0)
        {
            EndGame();
        }
    }

    void EndGame()
    {
        gameOverUI.SetActive(true);
    }


}
