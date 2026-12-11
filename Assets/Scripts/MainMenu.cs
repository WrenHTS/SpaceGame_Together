using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        // Loads the next scene in the Build Settings queue
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
