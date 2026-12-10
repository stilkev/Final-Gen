using UnityEngine;

public class KitchenSounds : MonoBehaviour
{
    [Header("AudioSources 3D (uno en cada objeto de la cocina)")]
    public AudioSource stoveSource;        // AudioSource 3D en la Estufa
    public AudioSource faucetSource;       // AudioSource 3D en el Grifo
    public AudioSource fridgeAlarmSource;  // AudioSource 3D en la Nevera

    [Header("Clips de la Cocina")]
    public AudioClip stoveClip;            // Stove2 (14s)
    public AudioClip faucetClip;           // Grifo.wav
    public AudioClip fridgeAlarmClip;      // Alarma.wav

    public void PlayStove()
    {
        if (stoveSource == null || stoveClip == null) return;
        stoveSource.PlayOneShot(stoveClip);
    }

    public void PlayFaucet()
    {
        if (faucetSource == null || faucetClip == null) return;
        faucetSource.PlayOneShot(faucetClip);
    }

    public void PlayFridgeAlarm()
    {
        if (fridgeAlarmSource == null || fridgeAlarmClip == null) return;
        fridgeAlarmSource.PlayOneShot(fridgeAlarmClip);
    }
}
