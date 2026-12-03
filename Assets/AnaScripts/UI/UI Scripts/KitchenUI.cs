using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KitchenTrackerUI : MonoBehaviour
{
    //HUD references
    public StoveInteraction stove;
    public FaucetInteract faucet;

    //Stove UI
    public TMP_Text stoveStatusText;
    public Slider stoveTimerSlider;

    //Faucet UI
    public TMP_Text faucetStatusText;

    // Set colors. 
    private readonly Color32 available = new Color32(0x83, 0xC9, 0x16, 0xFF); // green #83C916
    private readonly Color32 active = new Color32(0xFF, 0x95, 0x1C, 0xFF); // orange #FF951C
    private readonly Color32 used = new Color32(0xFF, 0xF1, 0xD3, 0x73); // beige 

    void Update()
    {
        UpdateStoveUI();
        UpdateFaucetUI();
    }

    void UpdateStoveUI()
    {
        if (stove == null) return;

        if (stoveTimerSlider != null)
        {
            stoveTimerSlider.maxValue = stove.stoveDuration;
            stoveTimerSlider.value = stove.remainingTime;
        }

        if (stove.isActive)
            SetStatus(stoveStatusText, "Activa", active, false);
        else if (stove.usedThisWave)
            SetStatus(stoveStatusText, "Usada", used, false);
        else
            SetStatus(stoveStatusText, "Disponible", available, true);
    }

    void UpdateFaucetUI()
    {
        if (faucet == null) return;

        if (faucet.usedThisWave)
            SetStatus(faucetStatusText, "Usado", used, false);
        else
            SetStatus(faucetStatusText, "Disponible", available, true);
    }

    void SetStatus(TMP_Text txt, string label, Color32 color, bool whiteShadow)
    {
        if (txt == null) return;
        txt.text = label;
        txt.color = color;

        Shadow shadow = txt.GetComponent<Shadow>();
        if (shadow != null) shadow.enabled = whiteShadow;
    }
}