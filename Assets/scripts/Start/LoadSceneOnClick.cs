using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneOnClick : MonoBehaviour
{
    public string sceneToLoad;

    public void LoadTargetScene()
    {
        Debug.Log("Attempting to load scene: " + sceneToLoad);
        SceneManager.LoadScene(sceneToLoad);
    }
}
