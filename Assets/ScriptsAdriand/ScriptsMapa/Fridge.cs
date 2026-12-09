using System;
using System.Collections;
using UnityEngine;
public class Fridge : MonoBehaviour
{
    [SerializeField] Renderer fridgeRenderer ;
    [SerializeField] Transform door; 
    [SerializeField] float doorOpenAngle = 100f;
    [SerializeField] GameObject victoryPanel;
    [SerializeField] GameObject pulseBanner;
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
        if(victoryPanel != null)
        {
            victoryPanel.SetActive(false); 
        }
        if (pulseBanner != null)
        {
            pulseBanner.SetActive(false);
        }
    } 
    
    // Los textos de la oleada ahora los muestra WaveHUD; la nevera solo avisa, tiembla y se abre
    public void WarnPulse()
    {
        StartCoroutine(Warn(warningDuration));
    }

    IEnumerator Warn(float duration)
    {
        if (pulseBanner != null)
        {
            pulseBanner.SetActive(true);
        }
        if (warningSound != null)
        {
            warningSound.Play();
        }
        float t = 0f;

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

    void ResetWarning()
    {
        transform.position = originalPos;
        if (fridgeRenderer != null)
        {
            fridgeRenderer.material.color = originalColor;
        }
        if (pulseBanner != null)
        {
            pulseBanner.SetActive(false);
        }
    }

    public void Open()
    {
        StartCoroutine(OpenDoor());
    }

    IEnumerator OpenDoor()
    {
        Quaternion start = door.localRotation;
        Quaternion end = start * Quaternion.Euler(0f, doorOpenAngle, 0f );
        float t = 0f;
        while(t< 1f)
        {
            t += Time.deltaTime; 
            door.localRotation = Quaternion.Slerp(start, end, t); 
            yield return null; 
        }
        if(victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }
}
