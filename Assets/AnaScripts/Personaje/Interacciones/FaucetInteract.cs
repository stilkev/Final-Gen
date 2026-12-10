using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FaucetInteract : MonoBehaviour
{
    [Header("HUD & Audio")]
    public GameObject faucetInteractionUI;
    public KitchenSounds kitchenSounds;
    public GameObject waterVfx;

    [Header("Puddles")]
    public GameObject puddles;
    public GameObject[] puddleList;
    public float targetY = -0.32f;
    public float puddleFloorY = 0.07f;
    public float growDuration = 0.85f;
    public float staggerDelay = 0.15f;

    public bool usedThisWave = false;

    class PuddleSlot
    {
        public GameObject instance;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 targetScale;
    }

    readonly List<PuddleSlot> slots = new List<PuddleSlot>();
    GameObject puddleTemplate;
    bool playerIsNear = false;

    void Awake()
    {
        InitializePuddleSlots();
    }

    void InitializePuddleSlots()
    {
        slots.Clear();
        List<GameObject> sources = new List<GameObject>();

        if (puddleList != null && puddleList.Length > 0)
        {
            foreach (GameObject p in puddleList)
            {
                if (p != null && !sources.Contains(p))
                    sources.Add(p);
            }
        }
        else if (puddles != null)
        {
            sources.Add(puddles);
        }

        if (sources.Count == 0) return;

        puddleTemplate = Instantiate(sources[0]);
        puddleTemplate.name = "Puddle_Template";
        puddleTemplate.SetActive(false);

        foreach (GameObject src in sources)
        {
            Vector3 pos = src.transform.position;
            pos.y = puddleFloorY;

            slots.Add(new PuddleSlot
            {
                instance = src,
                position = pos,
                rotation = src.transform.rotation,
                targetScale = src.transform.localScale
            });

            src.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerIsNear = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerIsNear = false;
    }

    void Update()
    {
        if (playerIsNear && !usedThisWave && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ActivateFaucet();
        }

        if (faucetInteractionUI != null)
            faucetInteractionUI.SetActive(playerIsNear && !usedThisWave);
    }

    public void ActivateFaucet()
    {
        usedThisWave = true;

        if (waterVfx != null)
        {
            waterVfx.SetActive(false);
            waterVfx.SetActive(true);
        }

        kitchenSounds?.PlayFaucet();

        StopAllCoroutines();
        StartCoroutine(SpawnAndGrowPuddles());
    }

    IEnumerator SpawnAndGrowPuddles()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            PuddleSlot slot = slots[i];
            if (slot.instance == null && puddleTemplate != null)
            {
                slot.instance = Instantiate(puddleTemplate, slot.position, slot.rotation);
                slot.instance.name = $"Puddle_Wave_{i}";
            }

            if (slot.instance != null)
            {
                slot.instance.transform.position = slot.position;
                slot.instance.transform.rotation = slot.rotation;
                StartCoroutine(GrowPuddleRoutine(slot.instance, slot.targetScale));
            }

            if (staggerDelay > 0f && i < slots.Count - 1)
                yield return new WaitForSeconds(staggerDelay);
        }
    }

    IEnumerator GrowPuddleRoutine(GameObject puddle, Vector3 targetScale)
    {
        if (puddle == null) yield break;

        Vector3 startScale = new Vector3(0.01f, targetScale.y, 0.01f);
        puddle.transform.localScale = startScale;
        puddle.SetActive(true);

        foreach (ParticleSystem ps in puddle.GetComponentsInChildren<ParticleSystem>(true))
        {
            ps.Clear(true);
            ps.Play(true);
        }

        float duration = Mathf.Max(0.05f, growDuration);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (puddle == null) yield break;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            puddle.transform.localScale = new Vector3(
                Mathf.Lerp(startScale.x, targetScale.x, eased),
                targetScale.y,
                Mathf.Lerp(startScale.z, targetScale.z, eased));

            yield return null;
        }

        if (puddle != null)
            puddle.transform.localScale = targetScale;
    }

    public void ResetForNewWave()
    {
        usedThisWave = false;
    }

    void OnDestroy()
    {
        if (puddleTemplate != null)
            Destroy(puddleTemplate);
    }
}
