using System;
using System.Collections;
using UnityEngine;

// La nevera avisa cada pulso de enemigos (tiembla y se pone roja) y se abre al ganar.
public class Fridge : MonoBehaviour
{
    [SerializeField] Renderer fridgeRenderer;
    [SerializeField] Transform door;
    [SerializeField] float doorOpenAngle = 100f;
    [SerializeField] GameObject victoryPanel;
    [SerializeField] AudioSource warningSound;
    [SerializeField] Color warningColor = Color.red;
    [SerializeField] float warningDuration = 1.5f;
    [SerializeField] float shakeStrength = 0.05f;

    Color originalColor;
    Vector3 originalPos;

    void Awake()
    {
        if (fridgeRenderer != null)
        {
            originalColor = fridgeRenderer.material.color;
        }
        originalPos = transform.position;
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    // La llama el WaveManager antes de cada pulso de enemigos.
    public void WarnPulse()
    {
        StartCoroutine(Warn(warningDuration));
    }

    IEnumerator Warn(float duration)
    {
        if (warningSound != null)
        {
            warningSound.Play();
        }
        float t = 0f;

        // Hacemos temblar la nevera y parpadear su color.
        while (t < duration)
        {
            t += Time.deltaTime;
            transform.position = originalPos + UnityEngine.Random.insideUnitSphere * shakeStrength;
            if (fridgeRenderer != null)
            {
                float pulse = Mathf.PingPong(t * 4f, 1f);
                fridgeRenderer.material.color = Color.Lerp(originalColor, warningColor, pulse);
            }
            yield return null;
        }

        ResetWarning();
    }

    // Devolvemos la nevera a su posición y color originales.
    void ResetWarning()
    {
        transform.position = originalPos;
        if (fridgeRenderer != null)
        {
            fridgeRenderer.material.color = originalColor;
        }
    }

    // La llama el WaveManager al terminar todas las oleadas.
    public void Open()
    {
        StartCoroutine(OpenDoor());
    }

    IEnumerator OpenDoor()
    {
        // Giramos la puerta en 1 segundo y luego mostramos el panel de victoria.
        Quaternion start = door.localRotation;
        Quaternion end = start * Quaternion.Euler(0f, doorOpenAngle, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            door.localRotation = Quaternion.Slerp(start, end, t);
            yield return null;
        }
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }
}
