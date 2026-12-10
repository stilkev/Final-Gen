using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Audio Manager")]
    [SerializeField] private MenuAudioManager menuAudio;

    [Header("Main Panels")]
    [SerializeField] private GameObject pauseMenuRoot;
    [SerializeField] private GameObject buttonsOptionPanel;
    [SerializeField] private GameObject optionsPanel;

    [Header("Pause Menu Buttons")]
    [SerializeField] private Button optionButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitButton;

    [Header("Options Menu Buttons")]
    [FormerlySerializedAs("returnButton")]
    [SerializeField] private Button returnMainMenuButton;
    [SerializeField] private Button soundOptionsButton;
    [SerializeField] private Button informationOptionsButton;

    [Header("Internal Options Panels")]
    [SerializeField] private GameObject soundPanel;
    [SerializeField] private GameObject informationPanel;

    [Header("Gameplay Actions")]
    [SerializeField] private UnityEvent onResumeGame = new UnityEvent();
    [SerializeField] private UnityEvent onRestartGame = new UnityEvent();
    [SerializeField] private UnityEvent onExitGame = new UnityEvent();

    private void OnEnable()
    {
        RegisterButtons();
        InitializeMenu();

        PauseGame();
    }

    private void OnDisable()
    {
        UnregisterButtons();
    }

    private void PauseGame()
    {
        menuAudio?.PlayPause();
        Time.timeScale = 0f;
    }

    private void RegisterButtons()
    {
        BindButton(optionButton, ShowOptionsMenu, nameof(optionButton));
        BindButton(resumeButton, ResumeGame, nameof(resumeButton));
        BindButton(restartButton, RestartGame, nameof(restartButton));
        BindButton(exitButton, ExitGame, nameof(exitButton));
        BindButton(returnMainMenuButton, ShowPauseMenu,
            nameof(returnMainMenuButton));
        BindButton(soundOptionsButton, ShowSoundPanel,
            nameof(soundOptionsButton));
        BindButton(informationOptionsButton, ShowInformationPanel,
            nameof(informationOptionsButton));
    }

    private void UnregisterButtons()
    {
        UnbindButton(optionButton, ShowOptionsMenu);
        UnbindButton(resumeButton, ResumeGame);
        UnbindButton(restartButton, RestartGame);
        UnbindButton(exitButton, ExitGame);
        UnbindButton(returnMainMenuButton, ShowPauseMenu);
        UnbindButton(soundOptionsButton, ShowSoundPanel);
        UnbindButton(informationOptionsButton, ShowInformationPanel);
    }

    private void BindButton(Button button, UnityAction action, string fieldName)
    {
        if (button == null)
        {
            Debug.LogWarning($"PauseMenuManager: Assign {fieldName}.", this);
            return;
        }

        button.onClick.AddListener(action);
    }

    private void UnbindButton(Button button, UnityAction action)
    {
        if (button != null)
            button.onClick.RemoveListener(action);
    }

    public void InitializeMenu()
    {
        SetPanelState(optionsPanel, false, nameof(optionsPanel));
        SetPanelState(buttonsOptionPanel, true, nameof(buttonsOptionPanel));
        ActivateSoundPanel();
    }

    public void ShowOptionsMenu()
    {
        menuAudio?.PlayClick();

        SetPanelState(buttonsOptionPanel, false, nameof(buttonsOptionPanel));
        ActivateSoundPanel();
        SetPanelState(optionsPanel, true, nameof(optionsPanel));
    }

    public void ShowPauseMenu()
    {
        menuAudio?.PlayBack();
        InitializeMenu();
    }

    public void ShowSoundPanel()
    {
        menuAudio?.PlayClick();
        ActivateSoundPanel();
    }

    public void ShowInformationPanel()
    {
        menuAudio?.PlayClick();

        SetPanelState(soundPanel, false, nameof(soundPanel));
        SetPanelState(informationPanel, true, nameof(informationPanel));
    }

    private void ActivateSoundPanel()
    {
        SetPanelState(informationPanel, false, nameof(informationPanel));
        SetPanelState(soundPanel, true, nameof(soundPanel));
    }

    public void ResumeGame()
    {
        menuAudio?.PlayResume();
        Time.timeScale = 1f;
        pauseMenuRoot.SetActive(false);

        onResumeGame.Invoke();
    }

    public void RestartGame()
    {
        menuAudio?.PlayClick();
        Time.timeScale = 1f;
        onRestartGame.Invoke();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitGame()
    {
        menuAudio?.PlayBack();
        onExitGame.Invoke();
        Time.timeScale = 1f;

        pauseMenuRoot.SetActive(false);
        SceneManager.LoadScene("CamiloScene", LoadSceneMode.Single);
        
    }

    private void SetPanelState(GameObject panel, bool active, string fieldName)
    {
        if (panel == null)
        {
            Debug.LogError($"PauseMenuManager: Assign {fieldName}.", this);
            return;
        }

        panel.SetActive(active);
    }
}
