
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

        fishImage.sprite = fish.fishIcon;

        // Ikan terkunci menjadi siluet abu-abu
        fishImage.color = unlocked
            ? Color.white
            : Color.gray;

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(() =>
        {
            onSelected?.Invoke(currentFish);
        });
    }
}
