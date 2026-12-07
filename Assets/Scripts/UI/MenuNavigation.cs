using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuNavigation : MonoBehaviour
{
    private void Start()
    {
        ConnectButton("PlayButton", OpenGamePlay);
        ConnectButton("ControlsButton", OpenControls);
        ConnectButton("CreditsButton", OpenCredits);
        ConnectButton("BackToMenuButton", OpenMainMenu);
    }

    private void ConnectButton(string buttonName, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = GameObject.Find(buttonName);
        if (buttonObject == null) return;

        Button button = buttonObject.GetComponent<Button>();
        if (button == null)
        {
            Debug.LogError("Button component not found on: " + buttonName);
            return;
        }

        button.onClick.AddListener(action);
    }

    public void OpenGamePlay() { SceneManager.LoadScene("MainGame"); }
    public void OpenControls() { SceneManager.LoadScene("Controls"); }
    public void OpenCredits() { SceneManager.LoadScene("Credits"); }
    public void OpenMainMenu() { SceneManager.LoadScene("MainMenu"); }
}
