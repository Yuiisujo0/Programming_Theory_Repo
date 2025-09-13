using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    void OnEnable()
    {
        SceneManager.sceneLoaded += (scene, mode) =>
        {
            Debug.Log($"Scene loaded: {scene.name}");
        };
    }

    void Update()
    {
        foreach (var go in FindObjectsOfType<GameObject>())
        {
            if (go.hideFlags == HideFlags.None && !go.activeInHierarchy)
                continue;

            // Only log newly created objects
            if (!logged.Contains(go))
            {
                logged.Add(go);
                Debug.Log($"Object appeared: {go.name}", go);
            }
        }
    }

    private HashSet<GameObject> logged = new HashSet<GameObject>();
}
