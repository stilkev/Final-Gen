using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CutleyBox : MonoBehaviour
{
    //HUD references:
    public GameObject boxInteractionUI;
    public GameObject box0InteractionUI;

    // initial quantity based on GDD
    public int initialSpoons = 3;
    public int initialForks = 5;
    public int initialKnives = 4;

    //Verify if player is near. 
    public bool playerIsNear = false;

    //stores cutlery in a list based on culery quantity 
    private List<string> cutleryCount = new List<string>();

    //we will store player's script here. 
    public  PlayerController player;


    void Start()
    {
        //list creation.
        for (int i = 0; i < initialKnives; i++) cutleryCount.Add("Knive");
        for (int i = 0; i < initialForks; i++) cutleryCount.Add("Fork");
        for (int i = 0; i < initialSpoons; i++) cutleryCount.Add("Spoon");
    }

    // Update is called once per frame
    void Update()
    {
        //if player is near to the culeryBox and press E, adds a random cutlery to the player's inventory. 
        if (playerIsNear && Keyboard.current.eKey.wasPressedThisFrame)
        {
            GiveRandomCutlery();
        }

    }

    //Checks if player is near.
    private void OnTriggerEnter(Collider other)
    {
        //if cutley box colides with something different than player, return. 
        if (!other.gameObject.CompareTag("Player")) return;
        
        //if it is the player, stores the Player controller script. 
        player = other.GetComponent<PlayerController>();
        playerIsNear = true;

        if (cutleryCount.Count == 0) box0InteractionUI.gameObject.SetActive(true);
        else boxInteractionUI.gameObject.SetActive(true);

    }

    //check if player has gone. 
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;
            playerIsNear = false;
        }

        box0InteractionUI.gameObject.SetActive(false);
        boxInteractionUI.gameObject.SetActive(false);

    }

    //stores random cutlery in player inventory.
    void GiveRandomCutlery()
    {
        //first, check if there is remaining cutlery. 
        if (cutleryCount.Count == 0)
        {
            Debug.Log("No quedan cubiertos en la caja.");
            return; //if not, return.
        }

        //choose a random int between 0 and cultery list range. 
        int randomIndex = Random.Range(0, cutleryCount.Count);

        //checks what is the cutlery chosen
        string chosenCutlery = cutleryCount[randomIndex];

        // adds the cutlery to player's inventory. 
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

        player.GetComponent<PlayerSounds>().PlayPickup();

        //removes chosen cutlery from cutlery list. 
        cutleryCount.RemoveAt(randomIndex);
    }
}
