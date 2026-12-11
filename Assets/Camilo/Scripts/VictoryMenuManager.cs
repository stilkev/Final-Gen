using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryMenuManager : MonoBehaviour
{
    [SerializeField] private MenuAudioManager menuAudio;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button returnMainMenuButton;

    private void OnEnable()
    {
        Time.timeScale = 0f;
        Bind(creditsButton, OpenCredits);
        Bind(mainMenuButton, ReturnToMainMenu);
        Bind(returnMainMenuButton, ReturnToMainMenu);
    }

    private void OnDisable()
    {
        Unbind(creditsButton, OpenCredits);
        Unbind(mainMenuButton, ReturnToMainMenu);
        Unbind(returnMainMenuButton, ReturnToMainMenu);
    }

    private void Bind(Button btn, UnityEngine.Events.UnityAction action)
    {
        if (btn == null) return;
        btn.onClick.RemoveListener(action);
        btn.onClick.AddListener(action);
    }

    private void Unbind(Button btn, UnityEngine.Events.UnityAction action)
    {
        if (btn != null)
            btn.onClick.RemoveListener(action);
    }

    public void OpenCredits()
    {
        menuAudio?.PlayClick();
        MenuManager.OpenCreditsOnLoad = true;
        MenuManager.SkipMainMenuOnLoad = false;
        WaveManager.CurrentWave = 0;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        menuAudio?.PlayBack();
        MenuManager.OpenCreditsOnLoad = false;
        MenuManager.SkipMainMenuOnLoad = false;
        WaveManager.CurrentWave = 0;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
