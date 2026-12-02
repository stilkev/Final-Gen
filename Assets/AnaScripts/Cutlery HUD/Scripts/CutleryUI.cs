using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CutleryUI : MonoBehaviour
{
    //With this, Cutlery UI will get access to player's script. 
    public PlayerController player; 

    //Buttons
    public Button forkButton;
    public Button kniveButton;
    public Button spoonButton;

    //Cuantity Text
    public TMP_Text forkText;
    public TMP_Text kniveText;
    public TMP_Text spoonText;
    void Update()
    {
        // Shows how many pieces of cultlery player has. 
        forkText.text = player.forks.ToString();
        kniveText.text = player.knive.ToString();
        spoonText.text = player.spoons.ToString();

        // Buttons are interactable if player does not have remaining cutlery. 
        forkButton.interactable = player.forks > 0;
        kniveButton.interactable = player.knive > 0;
        spoonButton.interactable = player.spoons > 0;
    }
}
