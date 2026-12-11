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
    [SerializeField] private GameObject instructionsMenu;

    [Header("Gameplay Actions")]
    [SerializeField] private UnityEvent onResumeGame = new UnityEvent();
    [SerializeField] private UnityEvent onRestartGame = new UnityEvent();
    [SerializeField] private UnityEvent onExitGame = new UnityEvent();
    [SerializeField] private GameObject mainMenuToReturn;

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
        if (soundOptionsButton != null)
            soundOptionsButton.onClick.AddListener(ShowSoundPanel);
        if (informationOptionsButton != null)
        {
            if (instructionsMenu != null)
                informationOptionsButton.onClick.AddListener(ShowInstructionsMenu);
            else
                informationOptionsButton.onClick.AddListener(ShowInformationPanel);
        }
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
        UnbindButton(informationOptionsButton, ShowInstructionsMenu);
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
        if (instructionsMenu != null) instructionsMenu.SetActive(false);
        SetPanelState(buttonsOptionPanel, true, nameof(buttonsOptionPanel));
        ActivateSoundPanel();
    }

    public void ShowInstructionsMenu()
    {
        menuAudio?.PlayClick();
        SetPanelState(buttonsOptionPanel, false, nameof(buttonsOptionPanel));
        SetPanelState(optionsPanel, false, nameof(optionsPanel));
        if (instructionsMenu != null)
        {
            var ctrl = instructionsMenu.GetComponent<InstructionsMenuController>();
            if (ctrl != null) ctrl.SetReturnTarget(buttonsOptionPanel);
            instructionsMenu.SetActive(true);
            instructionsMenu.transform.SetAsLastSibling();
        }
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
        if (informationPanel != null) informationPanel.SetActive(false);
        if (soundPanel != null && soundPanel != optionsPanel)
            soundPanel.SetActive(true);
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

        MenuManager.SkipMainMenuOnLoad = true;
        WaveManager.CurrentWave = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitGame()
    {
        menuAudio?.PlayBack();
        onExitGame.Invoke();

        pauseMenuRoot.SetActive(false);
        WaveManager.CurrentWave = 0;

        if (mainMenuToReturn != null)
        {
            MenuManager.SkipMainMenuOnLoad = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        MenuManager.SkipMainMenuOnLoad = false;
        Time.timeScale = 1f;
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
