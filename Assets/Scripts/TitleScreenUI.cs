using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenUI : MonoBehaviour
{
    public void StartGame()
    {
        // When the new scene finishes loading,
        // call our method to actually begin the gameplay.
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(1);   // 1 = index of your Game scene
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex == 1)   // make sure it is the Game scene
        {
            GameManager starter = FindObjectOfType<GameManager>();
            if (starter != null)
                starter.StartGame();
        }
        // Always remove the event subscription so it doesn’t run twice.
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
