
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    // ==============================
    // REFERENCIAS A LOS PANELES
    // ==============================

    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Other Menus")]
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject creditsPanel;


    // ==============================
    // NAVEGACION ENTRE MENUS
    // ==============================

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);

        optionsPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

    public void ShowOptions()
    {
        mainMenuPanel.SetActive(false);

        optionsPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    public void ShowCredits()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(false);

        creditsPanel.SetActive(true);
    }


    // ==============================
    // ACCIONES DEL MENU PRINCIPAL
    // ==============================

    public void PlayGame()
    {
        // TODO: Implementar carga de la escena Gameplay.
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
