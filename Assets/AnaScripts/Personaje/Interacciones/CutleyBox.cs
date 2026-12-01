using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Collections;

public class CutleyBox : MonoBehaviour
{
    public int initialSpoons = 3;
    public int initialForks = 5;
    public int initialKnives = 4;
    public bool playerIsNear = false;
    private List<string> cutleryCount = new List<string>();
    public  PlayerController player;


    void Start()
    {
        for (int i = 0; i < initialKnives; i++) cutleryCount.Add("Knive");
        for (int i = 0; i < initialForks; i++) cutleryCount.Add("Fork");
        for (int i = 0; i < initialSpoons; i++) cutleryCount.Add("Spoon");
    }

    // Update is called once per frame
    void Update()
    {

        if (playerIsNear && Keyboard.current.eKey.wasPressedThisFrame)
        {
            GiveRandomCutlery();
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        
        player = other.GetComponent<PlayerController>();
        playerIsNear = true;
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;
            playerIsNear = false;
        }
    }

    void GiveRandomCutlery()
    {
        if (cutleryCount.Count == 0)
        {
            Debug.Log("No quedan cubiertos en la caja.");
            return;
        }
        int randomIndex = Random.Range(0, cutleryCount.Count);
        string chosenCutlery = cutleryCount[randomIndex];
        // 2. Sumar el arma elegida al PlayerController
        switch (chosenCutlery)
        {
            case "Knive":
                player.knive++;
                break;
            case "Fork":
                player.forks++;
                break;
            case "Spoon":
                player.spoons++;
                break;
        }

        cutleryCount.RemoveAt(randomIndex);
    }
}
