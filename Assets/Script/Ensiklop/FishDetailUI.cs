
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
        if (fish == null)
            return;

        if (unlocked)
        {
            if (fish.unlockedIcon != null)
                fishImage.sprite = fish.unlockedIcon;

            fishName.text = fish.fishName;
            fishDescription.text = fish.description;
            fishRarity.text = fish.rarity.ToString();
        }
        else
        {
            if (fish.lockedIcon != null)
                fishImage.sprite = fish.lockedIcon;

            fishName.text = "???";
            fishDescription.text = "Ikan ini belum ditemukan.";
            fishRarity.text = "???";
        }

        fishImage.color = Color.white;
    }
}
