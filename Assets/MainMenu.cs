using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Debug.Log("MainMenu started");
    }

    public void StartGame()
    {
        Debug.Log("StartGame clicked");
        SceneManager.LoadScene("FittingRoomScene");
    }

    public void QuitGame()
    {
        Debug.Log("QuitGame clicked");
        Application.Quit();
    }
}

