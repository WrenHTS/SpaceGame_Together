using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Replace "MainMenu" with the exact name of your main menu scene
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
