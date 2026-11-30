using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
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
        ShowMainMenu();
    }

    public void PlayGame()
    {
        Debug.Log("Juego iniciando");
    }

    public void ShowMainMenu()
    {
        creditsMenu.SetActive(false);
        optionsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void ShowCreditsMenu()
    {
        mainMenu.SetActive(false);
        optionsMenu.SetActive(false);
        creditsMenu.SetActive(true);
    }

    public void ShowOptionsMenu()
    {
        mainMenu.SetActive(false);
        creditsMenu.SetActive(false);
        optionsMenu.SetActive(true);
        ShowSoundPanel();
    }

    public void ShowSoundPanel()
    {
        informationPanel.SetActive(false);
        soundPanel.SetActive(true);
    }

    public void ShowInformationPanel()
    {
        soundPanel.SetActive(false);
        informationPanel.SetActive(true);
    }
}
