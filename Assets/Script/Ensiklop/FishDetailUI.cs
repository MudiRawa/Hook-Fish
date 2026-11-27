
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishDetailUI : MonoBehaviour
{
    [Header("References")]
    public Image fishImage;
    public TMP_Text fishName;
    public TMP_Text fishDescription;
    public TMP_Text fishRarity;

    public void ShowDetail(FishData fish, bool unlocked)
    {
        fishImage.sprite = fish.fishIcon;

        if (unlocked)
        {
            fishImage.color = Color.white;

            fishName.text = fish.fishName;
            fishDescription.text = fish.description;
            fishRarity.text = fish.rarity.ToString();
        }
        else
        {
            fishImage.color = Color.gray;

            fishName.text = "???";
            fishDescription.text = "Ikan ini belum ditemukan.";
            fishRarity.text = "Unknown";
        }
    }
}
