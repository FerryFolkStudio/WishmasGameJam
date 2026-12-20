using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Interactable : MonoBehaviour
{
    private Scene currentScene;
    public GameObject player;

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

                gameObject.SetActive(false);

            }
        }
    }

    //IEnumerator DelayedSceneLoad(float duration, string sceneName)
    //{
    //    yield return new WaitForSecondsRealtime(duration);
    //    SceneManager.LoadScene(sceneName);
    //}

}
