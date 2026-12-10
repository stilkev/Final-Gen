using UnityEngine;
using UnityEngine.UI;

public class InformationPanelManager : MonoBehaviour
{
    [Header("Audio Manager")]
    [SerializeField] private MenuAudioManager menuAudio;

    [Header("Information Images")]
    [SerializeField] private GameObject[] informationImages;

    [Header("Navigation Buttons")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button previousButton;

    private int currentIndex = 0;

    private void OnEnable()
    {
        nextButton.onClick.AddListener(NextImage);
        previousButton.onClick.AddListener(PreviousImage);

        currentIndex = 0;
        UpdateInformationPanel();
    }

    private void OnDisable()
    {
        nextButton.onClick.RemoveListener(NextImage);
        previousButton.onClick.RemoveListener(PreviousImage);
    }

    public void NextImage()
    {
        if (currentIndex >= informationImages.Length - 1)
            return;

        menuAudio?.PlayClick();

        currentIndex++;
        UpdateInformationPanel();
    }

    public void PreviousImage()
    {
        if (currentIndex <= 0)
            return;

        menuAudio?.PlayClick();

        currentIndex--;
        UpdateInformationPanel();
    }

    private void UpdateInformationPanel()
    {
        for (int i = 0; i < informationImages.Length; i++)
        {
            informationImages[i].SetActive(i == currentIndex);
        }

        previousButton.interactable = currentIndex > 0;
        nextButton.interactable =
            currentIndex < informationImages.Length - 1;
    }
}