
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Audio Manager")]
    [SerializeField] private MenuAudioManager menuAudio;

    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject creditsMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject instructionsMenu;

    [Header("Main Menu Buttons")]
    [SerializeField] private Button buttonPlay;
    [SerializeField] private Button buttonOptions;
    [SerializeField] private Button buttonCredits;

    [Header("Return Buttons")]
    [SerializeField] private Button returnCreditsButton;
    [SerializeField] private Button returnOptionsButton;

    [Header("Options Buttons")]
    [SerializeField] private Button soundOptionsButton;
    [SerializeField] private Button informationOptionsButton;

    [Header("Options Panels")]
    [SerializeField] private GameObject soundPanel;
    [SerializeField] private GameObject informationPanel;

    [Header("Scene Mode")]
    [SerializeField] private bool playInCurrentScene = false;
    [SerializeField] private GameObject[] gameplayHUDs;

    public static bool SkipMainMenuOnLoad { get; set; } = false;
    public static bool OpenCreditsOnLoad { get; set; } = false;

    private void Awake()
    {
        if (!playInCurrentScene) return;

        if (SkipMainMenuOnLoad)
        {
            SkipMainMenuOnLoad = false;
            SetGameplayHUDsActive(true);
            Time.timeScale = 1f;
            gameObject.SetActive(false);
            return;
        }

        if (gameObject.activeSelf)
        {
            SetGameplayHUDsActive(false);
            Time.timeScale = 0f;
        }
    }

    private void OnEnable()
    {
        if (playInCurrentScene && !SkipMainMenuOnLoad)
        {
            SetGameplayHUDsActive(false);
        }
    }

    private void Start()
    {
        RegisterButtons();
        InitializeMenu();
        if (playInCurrentScene && gameObject.activeInHierarchy)
        {
            SetGameplayHUDsActive(false);
            Time.timeScale = 0f;
        }
    }

    private void RegisterButtons()
    {
        buttonPlay.onClick.AddListener(PlayGame);
        buttonOptions.onClick.AddListener(ShowOptionsMenu);
        buttonCredits.onClick.AddListener(ShowCreditsMenu);

        returnCreditsButton.onClick.AddListener(ShowMainMenu);

        if (returnOptionsButton != null)
        {
            returnOptionsButton.onClick.AddListener(ShowMainMenu);
        }

        if (soundOptionsButton != null)
            soundOptionsButton.onClick.AddListener(ShowSoundPanel);

        if (informationOptionsButton != null)
            informationOptionsButton.onClick.AddListener(ShowInstructionsMenu);
    }

    private void InitializeMenu()
    {
        creditsMenu.SetActive(false);
        optionsMenu.SetActive(false);
        if (instructionsMenu != null) instructionsMenu.SetActive(false);

        if (OpenCreditsOnLoad)
        {
            OpenCreditsOnLoad = false;
            mainMenu.SetActive(false);
            creditsMenu.SetActive(true);
            return;
        }

        mainMenu.SetActive(true);
    }

    public void PlayGame()
    {
        menuAudio?.PlayStart();

        if (playInCurrentScene)
        {
            SetGameplayHUDsActive(true);
            Time.timeScale = 1f;
            gameObject.SetActive(false);
            return;
        }

        SkipMainMenuOnLoad = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelConUI");
    }

    private void SetGameplayHUDsActive(bool active)
    {
        if (gameplayHUDs == null) return;
        foreach (var hud in gameplayHUDs)
        {
            if (hud != null)
                hud.SetActive(active);
        }
    }

    public void ShowMainMenu()
    {
        menuAudio?.PlayBack();

        creditsMenu.SetActive(false);
        optionsMenu.SetActive(false);
        if (instructionsMenu != null) instructionsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void ShowCreditsMenu()
    {
        menuAudio?.PlayClick();

        mainMenu.SetActive(false);
        optionsMenu.SetActive(false);
        if (instructionsMenu != null) instructionsMenu.SetActive(false);
        creditsMenu.SetActive(true);
    }

    public void ShowOptionsMenu()
    {
        menuAudio?.PlayClick();

        mainMenu.SetActive(false);
        creditsMenu.SetActive(false);
        if (instructionsMenu != null) instructionsMenu.SetActive(false);
        optionsMenu.SetActive(true);

        ActivateSoundPanel();
    }

    public void ShowInstructionsMenu()
    {
        menuAudio?.PlayClick();

        mainMenu.SetActive(false);
        creditsMenu.SetActive(false);
        optionsMenu.SetActive(false);
        if (instructionsMenu != null) instructionsMenu.SetActive(true);
    }

    public void ShowSoundPanel()
    {
        menuAudio?.PlayClick();

        ActivateSoundPanel();
    }

    public void ShowInformationPanel()
    {
        menuAudio?.PlayClick();

        soundPanel.SetActive(false);
        informationPanel.SetActive(true);
    }

    private void ActivateSoundPanel()
    {
        informationPanel.SetActive(false);
        soundPanel.SetActive(true);
    }

    private void OnDestroy()
    {
        if (buttonPlay != null)
            buttonPlay.onClick.RemoveListener(PlayGame);

        if (buttonOptions != null)
            buttonOptions.onClick.RemoveListener(ShowOptionsMenu);

        if (buttonCredits != null)
            buttonCredits.onClick.RemoveListener(ShowCreditsMenu);

        if (returnCreditsButton != null)
            returnCreditsButton.onClick.RemoveListener(ShowMainMenu);

        if (returnOptionsButton != null)
            returnOptionsButton.onClick.RemoveListener(ShowMainMenu);

        if (soundOptionsButton != null)
            soundOptionsButton.onClick.RemoveListener(ShowSoundPanel);

        if (informationOptionsButton != null)
            informationOptionsButton.onClick.RemoveListener(ShowInstructionsMenu);
    }
}
