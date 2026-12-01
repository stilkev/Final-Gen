using System;
using System.Collections;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
public class Fridge : MonoBehaviour
{
    [SerializeField] TMP_Text waveText;
    [SerializeField] Renderer fridgeRenderer ;
    [SerializeField] Transform door; 
    [SerializeField] float doorOpenAngle = 100f;
    [SerializeField] GameObject victoryPanel;
    [SerializeField] AudioSource warningSound;
    [SerializeField] Color warningColor = Color.red; 

    Color originalColor; 
    Vector3 originalPos;
    void Awake()
    {
        originalColor = fridgeRenderer.material.color;
        originalPos = transform.position; 
        if(victoryPanel != null)
        {
            victoryPanel.SetActive(false); 
        }
    } 
    
    public void ShowWave(int number, int total)
    {
        StopAllCoroutines();
        waveText.text = $"Oleada {number}/{total}";
    }

    public void ShowPause(float seconds)
    {
        StartCoroutine(Countdown(seconds)); 
    }
   
    IEnumerator Countdown(float seconds)
    {
        while(seconds > 0f)
        {
            waveText.text = $"Siguiente oleada en {Mathf.CeilToInt(seconds)}";
            seconds -= Time.deltaTime;
            yield return null; 
        }
    }

    public void WarnPulse()
    {
        StartCoroutine(Warn(1f)); 
    }

    IEnumerator Warn(float duration)
    {
        if(warningSound != null )
        {
            warningSound.Play();
        }
        float t = 0f;

        while(t > duration)
        {
            t += Time.deltaTime;
            transform.position = originalPos + UnityEngine.Random.insideUnitSphere * 0.03f;
            fridgeRenderer.material.color = Color.Lerp(warningColor, originalColor, t / duration);
            yield return null;
        }

        transform.position = originalPos;
        fridgeRenderer.material.color = originalColor;
    }

    public void Open()
    {
        StartCoroutine(OpenDoor());
    }

    IEnumerator OpenDoor()
    {
        waveText.text = "¡Llegaste a la nevera!";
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
