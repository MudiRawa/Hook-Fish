
using UnityEngine;

public class EncyclopediaUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject encyclopediaButton;
    public GameObject encyclopediaPanel;

    [Header("Fishing")]
    public FishingState fishingState;

    private void Start()
    {
        encyclopediaPanel.SetActive(false);
    }

    private void Update()
    {
        if (fishingState == null)
            return;

        bool isFishing = fishingState.IsFishing;

        encyclopediaButton.SetActive(!isFishing);

        if (isFishing && encyclopediaPanel.activeSelf)
        {
            encyclopediaPanel.SetActive(false);
        }
    }

    public void OpenPanel()
    {
        if (fishingState != null && fishingState.IsFishing)
            return;

        encyclopediaPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        encyclopediaPanel.SetActive(false);
    }
}
