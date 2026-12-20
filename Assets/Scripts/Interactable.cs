using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Interactable : MonoBehaviour
{
    private Scene currentScene;
    public GameObject player;
    public GameObject present1;
    public GameObject present2;
    public GameObject present3;

    private void Start()
    {
        currentScene = SceneManager.GetActiveScene();
        Debug.Log(currentScene.name);
    }

    public void Interact()
    {
        Debug.Log(gameObject.name + " was interacted with!");

        if (currentScene.name == "Livingroom")
        {
            Debug.Log("interacting with object in scene");

            if (gameObject.name == "ChristmasTree")
            {
                gameObject.tag = "InteractedObject";

                player.GetComponent<CompleteScreen>().OnComplete();

                present1.SetActive(true);
                present2.SetActive(true);
                present3.SetActive(true);

            }
        }
    }

    //IEnumerator DelayedSceneLoad(float duration, string sceneName)
    //{
    //    yield return new WaitForSecondsRealtime(duration);
    //    SceneManager.LoadScene(sceneName);
    //}

}
