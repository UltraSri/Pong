using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNavigation : MonoBehaviour
{
    public void OpenGamePlay()
    {
        SceneManager.LoadScene("Main Game");
    }

    public void OpenControls()
    {
        SceneManager.LoadScene("Controls");
    }

    public void OpenCredits()
    {
        SceneManager.LoadScene("Credits");
    }
}
