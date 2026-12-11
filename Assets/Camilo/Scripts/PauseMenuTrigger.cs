using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Toggles the pause menu when pressing Escape during gameplay.
/// </summary>
public class PauseMenuTrigger : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject victoryScreen;
    [SerializeField] private GameObject defeatScreen;

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (mainMenu != null && mainMenu.activeInHierarchy)
            return;
        if (victoryScreen != null && victoryScreen.activeInHierarchy)
            return;
        if (defeatScreen != null && defeatScreen.activeInHierarchy)
            return;
        if (pauseMenu == null)
            return;

        if (pauseMenu.activeSelf)
        {
            var manager = pauseMenu.GetComponent<PauseMenuManager>();
            if (manager != null)
                manager.ResumeGame();
            else
            {
                Time.timeScale = 1f;
                pauseMenu.SetActive(false);
            }
        }
        else
        {
            OpenPauseMenu();
        }
    }

    public void OpenPauseMenu()
    {
        if (mainMenu != null && mainMenu.activeInHierarchy)
            return;
        if (victoryScreen != null && victoryScreen.activeInHierarchy)
            return;
        if (defeatScreen != null && defeatScreen.activeInHierarchy)
            return;
        if (pauseMenu == null || pauseMenu.activeSelf)
            return;

        pauseMenu.SetActive(true);
    }
}
