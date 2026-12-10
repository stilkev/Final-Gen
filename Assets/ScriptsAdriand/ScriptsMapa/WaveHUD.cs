using TMPro;
using UnityEngine;

// Muestra en el HUD la información de la oleada. Solo lee datos del WaveManager.
public class WaveHUD : MonoBehaviour
{
    [SerializeField] WaveManager waveManager;
    [SerializeField] TMP_Text waveNumberText;   // "OLEADA 1 / 3"
    [SerializeField] TMP_Text waveNameText;     // "Calentamiento"
    [SerializeField] TMP_Text timerText;        // "00:48"
    [SerializeField] TMP_Text remainingText;    // "6 restantes"

    void Update()
    {
        if (waveManager == null) waveManager = WaveManager.Instance;
        if (waveManager == null) return;

        SetText(waveNumberText, $"OLEADA {waveManager.WaveNumber} / {waveManager.TotalWaves}");

        if (waveManager.Finished)
        {
            SetText(waveNameText, "¡Llegaste a la nevera!");
            SetText(remainingText, "0 restantes");
            return; // el reloj se queda congelado
        }

        SetText(waveNameText, waveManager.InPause ? "Descanso" : waveManager.WaveName);
        SetText(remainingText, $"{waveManager.Alive} restantes");   // solo los que están en el mapa

        // Pausa: cuenta atrás (redondea hacia arriba). Oleada: tiempo jugado.
        float t = waveManager.TimerSeconds;
        int seconds = waveManager.InPause ? Mathf.CeilToInt(t) : Mathf.FloorToInt(t);
        SetText(timerText, $"{seconds / 60:00}:{seconds % 60:00}");
    }

    // Solo cambia el texto si es distinto, para no regenerar la malla cada frame
    static void SetText(TMP_Text text, string value)
    {
        if (text != null && text.text != value) text.text = value;
    }
}
