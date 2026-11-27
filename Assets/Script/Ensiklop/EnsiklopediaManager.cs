
using System.Collections.Generic;
using UnityEngine;

public class EncyclopediaManager : MonoBehaviour
{
    [Header("Fish Database")]
    public List<FishData> allFish = new List<FishData>();

    [Header("UI References")]
    public Transform fishGrid;
    public GameObject fishSlotPrefab;
    public FishDetailUI detailUI;

    private const string SAVE_PREFIX = "FishUnlocked_";

    private void Start()
    {
        GenerateFishSlots();

        if (allFish.Count > 0 && allFish[0] != null)
            ShowFishDetail(allFish[0]);
    }

    private void GenerateFishSlots()
    {
        if (fishGrid == null || fishSlotPrefab == null)
        {
            Debug.LogError("FishGrid atau FishSlotPrefab belum diisi!");
            return;
        }

        foreach (Transform child in fishGrid)
            Destroy(child.gameObject);

        foreach (FishData fish in allFish)
        {
            if (fish == null)
                continue;

            GameObject slotObject = Instantiate(
                fishSlotPrefab,
                fishGrid
            );

            FishSlotUI slot = slotObject.GetComponent<FishSlotUI>();

            if (slot == null)
            {
                Debug.LogError("FishSlot tidak memiliki FishSlotUI!");
                continue;
            }

            bool unlocked = IsFishUnlocked(fish);

            slot.Setup(fish, unlocked, ShowFishDetail);
        }
    }

    public bool IsFishUnlocked(FishData fish)
    {
        if (fish == null)
            return false;

        return PlayerPrefs.GetInt(
            SAVE_PREFIX + fish.name,
            0
        ) == 1;
    }

    public void ShowFishDetail(FishData fish)
    {
        if (detailUI == null || fish == null)
            return;

        detailUI.ShowDetail(
            fish,
            IsFishUnlocked(fish)
        );
    }
}
