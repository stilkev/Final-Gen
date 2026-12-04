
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

    private void Start()
    {
        RegisterButtons();
        InitializeMenu();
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

        soundOptionsButton.onClick.AddListener(ShowSoundPanel);
        informationOptionsButton.onClick.AddListener(ShowInformationPanel);
    }

    private void InitializeMenu()
    {
        creditsMenu.SetActive(false);
        optionsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void PlayGame()
    {
        menuAudio?.PlayStart();

        SceneManager.LoadScene("MainScene");
    }

    public void ShowMainMenu()
    {
        menuAudio?.PlayBack();

        creditsMenu.SetActive(false);
        optionsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void ShowCreditsMenu()
    {
        menuAudio?.PlayClick();

        mainMenu.SetActive(false);
        optionsMenu.SetActive(false);
        creditsMenu.SetActive(true);
    }

    public void ShowOptionsMenu()
    {
        menuAudio?.PlayClick();

        mainMenu.SetActive(false);
        creditsMenu.SetActive(false);
        optionsMenu.SetActive(true);

        ActivateSoundPanel();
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
            informationOptionsButton.onClick.RemoveListener(ShowInformationPanel);
    }
}
