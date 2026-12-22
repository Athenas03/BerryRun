
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMainMenu : MonoBehaviour
{

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void GoToHowToPlay()
    {
        SceneManager.LoadScene(2);
    }
}
