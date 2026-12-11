using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla el menú de pausa integrado en HUD/Pausa:
/// Opciones (activa SoundPanel (1) centrado en HUD), Instrucciones (activa InstructionsMenu2 centrado en HUD),
/// Reiniciar escena, Volver al menú principal y Reanudar.
/// </summary>
public class HUDPausaController : MonoBehaviour
{
    [Header("Audio (Opcional)")]
    [SerializeField] private MenuAudioManager menuAudio;

    [Header("Botones de Pausa")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button instructionsButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Paneles Locales en HUD")]
    [SerializeField] private GameObject pausePanelRoot;
    [SerializeField] private GameObject hudSoundPanel;
    [SerializeField] private Button hudSoundReturnButton;
    [SerializeField] private GameObject hudInstructionsMenu;

    [Header("Menú Principal (solo para Volver al Menú Principal)")]
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject creditsMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject instructionsMenu;

    private void Awake()
    {
        if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
        if (optionsButton != null) optionsButton.onClick.AddListener(OpenOptions);
        if (instructionsButton != null) instructionsButton.onClick.AddListener(OpenInstructions);
        if (restartButton != null) restartButton.onClick.AddListener(RestartScene);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        if (hudSoundReturnButton != null) hudSoundReturnButton.onClick.AddListener(ReturnFromOptionsToPause);
    }

    private void OnEnable()
    {
        menuAudio?.PlayPause();
        Time.timeScale = 0f;
        if (pausePanelRoot != null) pausePanelRoot.SetActive(true);
        if (hudSoundPanel != null) hudSoundPanel.SetActive(false);
        if (hudInstructionsMenu != null) hudInstructionsMenu.SetActive(false);
    }

    public void ResumeGame()
    {
        menuAudio?.PlayResume();
        Time.timeScale = 1f;
        if (hudSoundPanel != null) hudSoundPanel.SetActive(false);
        if (hudInstructionsMenu != null) hudInstructionsMenu.SetActive(false);
        gameObject.SetActive(false);
    }

    public void OpenOptions()
    {
        menuAudio?.PlayClick();
        if (pausePanelRoot != null) pausePanelRoot.SetActive(false);
        if (hudInstructionsMenu != null) hudInstructionsMenu.SetActive(false);
        if (hudSoundPanel != null)
        {
            hudSoundPanel.SetActive(true);
            hudSoundPanel.transform.SetAsLastSibling();
        }
    }

    public void ReturnFromOptionsToPause()
    {
        menuAudio?.PlayBack();
        if (hudSoundPanel != null) hudSoundPanel.SetActive(false);
        if (pausePanelRoot != null) pausePanelRoot.SetActive(true);
    }

    public void OpenInstructions()
    {
        menuAudio?.PlayClick();
        if (pausePanelRoot != null) pausePanelRoot.SetActive(false);
        if (hudSoundPanel != null) hudSoundPanel.SetActive(false);
        if (hudInstructionsMenu != null)
        {
            var ctrl = hudInstructionsMenu.GetComponent<InstructionsMenuController>();
            if (ctrl != null)
                ctrl.SetReturnTarget(pausePanelRoot != null ? pausePanelRoot : gameObject);

            hudInstructionsMenu.SetActive(true);
            hudInstructionsMenu.transform.SetAsLastSibling();
        }
    }

    public void RestartScene()
    {
        menuAudio?.PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        menuAudio?.PlayBack();
        Time.timeScale = 1f;
        if (hudSoundPanel != null) hudSoundPanel.SetActive(false);
        if (hudInstructionsMenu != null) hudInstructionsMenu.SetActive(false);
        gameObject.SetActive(false);

        if (mainMenuCanvas != null && mainMenuPanel != null)
        {
            if (creditsMenu != null) creditsMenu.SetActive(false);
            if (optionsMenu != null) optionsMenu.SetActive(false);
            if (instructionsMenu != null) instructionsMenu.SetActive(false);
            mainMenuCanvas.SetActive(true);
            mainMenuPanel.SetActive(true);
        }
        else
        {
            SceneManager.LoadScene("CamiloScene");
        }
    }

    private void OnDestroy()
    {
        if (resumeButton != null) resumeButton.onClick.RemoveListener(ResumeGame);
        if (optionsButton != null) optionsButton.onClick.RemoveListener(OpenOptions);
        if (instructionsButton != null) instructionsButton.onClick.RemoveListener(OpenInstructions);
        if (restartButton != null) restartButton.onClick.RemoveListener(RestartScene);
        if (mainMenuButton != null) mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        if (hudSoundReturnButton != null) hudSoundReturnButton.onClick.RemoveListener(ReturnFromOptionsToPause);
    }
}
