using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ErrorMenuManager : MonoBehaviour
{
    [Header("Audio Manager")]
    [SerializeField] private MenuAudioManager menuAudio;

    [Header("Error Menu Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitButton;

    [Header("Scene Mode")]
    [SerializeField] private bool returnToCurrentSceneMainMenu = false;

    private const string MainMenuScene = "CamiloScene";

    private bool isChangingScene = false;

    private void OnEnable()
    {
        RegisterButtons();
    }

    private void OnDisable()
    {
        UnregisterButtons();
    }

    private void RegisterButtons()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(RestartGame);
            restartButton.onClick.AddListener(RestartGame);
        }

        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(ExitGame);
            exitButton.onClick.AddListener(ExitGame);
        }
    }

    private void UnregisterButtons()
    {
        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartGame);

        if (exitButton != null)
            exitButton.onClick.RemoveListener(ExitGame);
    }

    public void RestartGame()
    {
        if (isChangingScene)
            return;

        string currentScene = SceneManager.GetActiveScene().name;

        ChangeScene(currentScene, true);
    }

    public void ExitGame()
    {
        if (isChangingScene)
            return;

        string targetScene = returnToCurrentSceneMainMenu
            ? SceneManager.GetActiveScene().name
            : MainMenuScene;

        ChangeScene(targetScene, false);
    }

    private void ChangeScene(string sceneName, bool isRestart)
    {
        if (isChangingScene)
            return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"[ErrorMenu] Scene '{sceneName}' cannot be loaded. " +
                "Check the scene name and Build Profiles."
            );

            return;
        }

        isChangingScene = true;
        MenuManager.SkipMainMenuOnLoad = isRestart;
        WaveManager.CurrentWave = 0;

        if (menuAudio != null)
        {
            if (isRestart)
                menuAudio.PlayClick();
            else
                menuAudio.PlayBack();
        }

        float previousTimeScale = Time.timeScale;

        Time.timeScale = 1f;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        Debug.Log($"[ErrorMenu] Loading scene: {sceneName}");

        try
        {
            SceneManager.LoadSceneAsync(
                sceneName,
                LoadSceneMode.Single
            );
        }
        catch (System.Exception exception)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            isChangingScene = false;
            Time.timeScale = previousTimeScale;

            Debug.LogException(exception);
        }
    }

    private static void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;

        Time.timeScale = 1f;

        Debug.Log(
            $"[ErrorMenu] Scene loaded: {scene.name} | " +
            $"TimeScale: {Time.timeScale}"
        );
    }
}