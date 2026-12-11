using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Controla la navegación de las 3 páginas del manual de instrucciones (InstructionsMenu),
/// actualizando los botones de flecha, los puntos de paginación y el indicador de hoja.
/// </summary>
public class InstructionsMenuController : MonoBehaviour
{
    [Header("Audio (Opcional)")]
    [SerializeField] private MenuAudioManager menuAudio;

    [Header("Páginas")]
    [SerializeField] private GameObject[] pages;

    [Header("Navegación")]
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button closeButton;

    [Header("Paginación")]
    [SerializeField] private Image[] paginationDots;
    [SerializeField] private Sprite dotActiveSprite;
    [SerializeField] private Sprite dotInactiveSprite;
    [SerializeField] private TMP_Text pageIndicatorText;

    [Header("Al Cerrar (Opcional)")]
    [SerializeField] private GameObject returnMenu;

    private int currentPage = 0;

    private void Awake()
    {
        if (prevButton != null) prevButton.onClick.AddListener(PrevPage);
        if (nextButton != null) nextButton.onClick.AddListener(NextPage);
        if (closeButton != null) closeButton.onClick.AddListener(CloseMenu);
    }

    private void OnEnable()
    {
        ShowPage(0);
    }

    public void NextPage()
    {
        if (pages == null || currentPage >= pages.Length - 1) return;
        menuAudio?.PlayClick();
        ShowPage(currentPage + 1);
    }

    public void PrevPage()
    {
        if (pages == null || currentPage <= 0) return;
        menuAudio?.PlayClick();
        ShowPage(currentPage - 1);
    }

    public void ShowPage(int index)
    {
        if (pages == null || pages.Length == 0) return;
        currentPage = Mathf.Clamp(index, 0, pages.Length - 1);

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null)
                pages[i].SetActive(i == currentPage);
        }

        UpdateNavigationUI();
    }

    public void SetReturnTarget(GameObject target)
    {
        returnMenu = target;
    }

    public void CloseMenu()
    {
        menuAudio?.PlayBack();
        gameObject.SetActive(false);
        if (returnMenu != null)
            returnMenu.SetActive(true);
    }

    private void UpdateNavigationUI()
    {
        bool hasPrev = currentPage > 0;
        bool hasNext = pages != null && currentPage < pages.Length - 1;

        if (prevButton != null)
        {
            prevButton.interactable = hasPrev;
            var img = prevButton.GetComponent<Image>();
            if (img != null) img.color = hasPrev ? Color.white : new Color(1f, 1f, 1f, 0.35f);
        }

        if (nextButton != null)
        {
            nextButton.interactable = hasNext;
            var img = nextButton.GetComponent<Image>();
            if (img != null) img.color = hasNext ? Color.white : new Color(1f, 1f, 1f, 0.35f);
        }

        if (paginationDots != null)
        {
            for (int i = 0; i < paginationDots.Length; i++)
            {
                if (paginationDots[i] == null) continue;
                bool active = i == currentPage;
                if (dotActiveSprite != null && dotInactiveSprite != null)
                    paginationDots[i].sprite = active ? dotActiveSprite : dotInactiveSprite;
                paginationDots[i].rectTransform.localScale = active ? Vector3.one * 1.2f : Vector3.one;
            }
        }

        if (pageIndicatorText != null && pages != null)
        {
            pageIndicatorText.text = $"INSTRUCCIONES • HOJA {currentPage + 1} / {pages.Length}";
        }
    }

    private void OnDestroy()
    {
        if (prevButton != null) prevButton.onClick.RemoveListener(PrevPage);
        if (nextButton != null) nextButton.onClick.RemoveListener(NextPage);
        if (closeButton != null) closeButton.onClick.RemoveListener(CloseMenu);
    }
}
