using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Controla el HUD de cubiertos: muestra las cantidades disponibles, habilita los botones,
/// inicia sin ningún cubierto seleccionado y actualiza el sprite del cuadro según la selección activa.
/// </summary>
public class CutleryUI : MonoBehaviour
{
    // With this, Cutlery UI will get access to player's script.
    public PlayerController player;

    [Header("Botones")]
    public Button forkButton;
    public Button kniveButton;
    public Button spoonButton;

    [Header("Textos de Cantidad")]
    public TMP_Text forkText;
    public TMP_Text kniveText;
    public TMP_Text spoonText;

    [Header("Sprites del Cuadro")]
    public Sprite normalSlotSprite;
    public Sprite selectedSlotSprite;

    [Header("Cuadros de los Botones (Opcional)")]
    public Image forkFrame;
    public Image kniveFrame;
    public Image spoonFrame;

    private int selectedIndex = -1; // -1 = ningún cubierto seleccionado

    private void Awake()
    {
        if (forkFrame == null && forkButton != null) forkFrame = forkButton.GetComponent<Image>();
        if (kniveFrame == null && kniveButton != null) kniveFrame = kniveButton.GetComponent<Image>();
        if (spoonFrame == null && spoonButton != null) spoonFrame = spoonButton.GetComponent<Image>();
    }

    private void Start()
    {
        if (forkButton != null) forkButton.onClick.AddListener(() => SelectCutlery(0));
        if (kniveButton != null) kniveButton.onClick.AddListener(() => SelectCutlery(1));
        if (spoonButton != null) spoonButton.onClick.AddListener(() => SelectCutlery(2));

        UpdateFrames();
    }

    private void Update()
    {
        if (player == null) return;

        // Shows how many pieces of cutlery player has.
        if (forkText != null) forkText.text = player.forks.ToString();
        if (kniveText != null) kniveText.text = player.knive.ToString();
        if (spoonText != null) spoonText.text = player.spoons.ToString();

        // Buttons are interactable if player has remaining cutlery.
        if (forkButton != null) forkButton.interactable = player.forks > 0;
        if (kniveButton != null) kniveButton.interactable = player.knive > 0;
        if (spoonButton != null) spoonButton.interactable = player.spoons > 0;

        if (selectedIndex != -1 && GetCount(selectedIndex) <= 0)
        {
            selectedIndex = -1;
        }

        UpdateFrames();
    }

    private int GetCount(int index)
    {
        return index switch
        {
            0 => player.forks,
            1 => player.knive,
            2 => player.spoons,
            _ => 0,
        };
    }

    private void SelectCutlery(int index)
    {
        if (player == null) return;
        selectedIndex = index;
        player.SelectWeapon(index);
        UpdateFrames();
    }

    private void UpdateFrames()
    {
        if (player == null) return;

        UpdateSlotFrame(forkFrame, selectedIndex == 0);
        UpdateSlotFrame(kniveFrame, selectedIndex == 1);
        UpdateSlotFrame(spoonFrame, selectedIndex == 2);
    }

    private void UpdateSlotFrame(Image frame, bool isSelected)
    {
        if (frame == null) return;

        Sprite targetSprite = isSelected ? selectedSlotSprite : normalSlotSprite;
        if (targetSprite != null && frame.sprite != targetSprite)
        {
            frame.sprite = targetSprite;
        }
    }
}
