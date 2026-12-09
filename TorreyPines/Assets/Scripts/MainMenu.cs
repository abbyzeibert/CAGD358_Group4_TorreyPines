using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject tutorialScreen;

    public void OpenScanner()
    {
        SceneManager.LoadScene("NewButtonScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenTutorialScreen()
    {
        tutorialScreen.SetActive(true);
    }

    private void CloseTutorialScreen()
    {
        tutorialScreen.SetActive(false);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
