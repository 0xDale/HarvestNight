using UnityEngine;
using UnityEngine.SceneManagement;

// Стартовый экран: кнопки Play и Quit.
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string levelScene = "Level01";

    public void Play()
    {
        SceneManager.LoadScene(levelScene);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
