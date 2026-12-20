using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    [SerializeField] private string startMenuSceneName = "StartMenu";

    public void GoToMenu()
    {
        SceneManager.LoadScene(startMenuSceneName, LoadSceneMode.Single);
    }
}