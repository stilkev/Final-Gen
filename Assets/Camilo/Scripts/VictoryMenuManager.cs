using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryMenuManager : MonoBehaviour
{
    [SerializeField] private MenuAudioManager menuAudio;
    [SerializeField] private Button returnMainMenuButton;

    private void OnEnable()
    {
        Time.timeScale = 0f;
        if (returnMainMenuButton != null)
        {
            returnMainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
            returnMainMenuButton.onClick.AddListener(ReturnToMainMenu);
        }
    }

    private void OnDisable()
    {
        if (returnMainMenuButton != null)
            returnMainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
    }

    public void ReturnToMainMenu()
    {
        menuAudio?.PlayBack();
        MenuManager.SkipMainMenuOnLoad = false;
        WaveManager.CurrentWave = 0;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
