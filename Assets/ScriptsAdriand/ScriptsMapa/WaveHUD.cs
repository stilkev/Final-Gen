using TMPro;
using UnityEngine;

// Muestra en el HUD la información de la oleada. Solo lee datos del WaveManager.
public class WaveHUD : MonoBehaviour
{
    [SerializeField] WaveManager waveManager;
    [SerializeField] TMP_Text waveNumberText;
    [SerializeField] TMP_Text waveNameText;
    [SerializeField] TMP_Text timerText;
    [SerializeField] TMP_Text remainingText;

    void Update()
    {
        if (waveManager == null) waveManager = WaveManager.Instance;
        if (waveManager == null) return;

        SetText(waveNumberText, $"OLEADA {waveManager.WaveNumber} / {waveManager.TotalWaves}");

        // Al terminar dejamos el reloj congelado.
        if (waveManager.Finished)
        {
            SetText(waveNameText, "¡Llegaste a la nevera!");
            SetText(remainingText, "0 restantes");
            return;
        }

        // Mostramos solo los enemigos que están en el mapa.
        SetText(waveNameText, waveManager.InPause ? "Descanso" : waveManager.WaveName);
        SetText(remainingText, $"{waveManager.Alive} restantes");

        // Pausa: cuenta atrás (redondea hacia arriba). Oleada: tiempo jugado.
        float t = waveManager.TimerSeconds;
        int seconds = waveManager.InPause ? Mathf.CeilToInt(t) : Mathf.FloorToInt(t);
        SetText(timerText, $"{seconds / 60:00}:{seconds % 60:00}");
    }

    // Solo cambiamos el texto si es distinto, para no regenerarlo cada frame.
    static void SetText(TMP_Text text, string value)
    {
        if (text != null && text.text != value) text.text = value;
    }
}
