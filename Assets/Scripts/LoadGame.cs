using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadGame : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";

    // Hook this to the Play button
    public void Load()
    {
        SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
    }

    // (Optional) Hook to a Quit button
    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}