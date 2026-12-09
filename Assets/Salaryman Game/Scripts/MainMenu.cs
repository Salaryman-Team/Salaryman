using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void startGame()
    {
        SceneManager.LoadScene("Test Weapon Selection");
    }

    public void quit()
    {
        Application.Quit();
    }
}
