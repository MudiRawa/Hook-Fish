
using System;
using UnityEngine;
using UnityEngine.UI;

public class FishSlotUI : MonoBehaviour
{
    [Header("References")]
    public Image fishImage;
    public Button button;

    private FishData currentFish;
    private Action<FishData> onSelected;

    public void Setup(
        FishData fish,
        bool unlocked,
        Action<FishData> callback
    )
    {
        currentFish = fish;
        onSelected = callback;

        if (unlocked)
        {
            if (fish.unlockedIcon != null)
                fishImage.sprite = fish.unlockedIcon;
        }
        else
        {
            if (fish.lockedIcon != null)
                fishImage.sprite = fish.lockedIcon;
        }

        fishImage.color = Color.white;

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(() =>
        {
            onSelected?.Invoke(currentFish);
        });
    }
}
