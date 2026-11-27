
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

    private HashSet<string> caughtFish = new HashSet<string>();

    private const string SAVE_PREFIX = "FishUnlocked_";

    private void OnEnable()
    {
        FishingState.OnFishCaught += RegisterCaughtFish;
    }

    private void OnDisable()
    {
        FishingState.OnFishCaught -= RegisterCaughtFish;
    }

    private void Start()
    {
        LoadCollection();
        GenerateFishSlots();

        if (allFish.Count > 0)
            ShowFishDetail(allFish[0]);
    }

    private void LoadCollection()
    {
        caughtFish.Clear();

        foreach (FishData fish in allFish)
        {
            if (fish == null) continue;

            if (PlayerPrefs.GetInt(SAVE_PREFIX + fish.name, 0) == 1)
            {
                caughtFish.Add(fish.name);
            }
        }
    }

    private void GenerateFishSlots()
    {
        foreach (Transform child in fishGrid)
        {
            Destroy(child.gameObject);
        }

        foreach (FishData fish in allFish)
        {
            if (fish == null) continue;

            GameObject slotObject = Instantiate(
                fishSlotPrefab,
                fishGrid
            );

            FishSlotUI slot = slotObject.GetComponent<FishSlotUI>();

            bool unlocked = IsFishUnlocked(fish);

            slot.Setup(fish, unlocked, ShowFishDetail);
        }
    }

    private void RegisterCaughtFish(FishData fish)
    {
        if (fish == null) return;

        // Cek apakah ikan ada di database
        if (!allFish.Contains(fish))
        {
            Debug.LogWarning(
                fish.fishName + " belum terdaftar di Fish Database."
            );
            return;
        }

        // Tidak perlu membuka ulang ikan yang sudah ditemukan
        if (caughtFish.Contains(fish.name))
            return;

        caughtFish.Add(fish.name);

        PlayerPrefs.SetInt(SAVE_PREFIX + fish.name, 1);
        PlayerPrefs.Save();

        Debug.Log("Encyclopedia unlocked: " + fish.fishName);

        GenerateFishSlots();
    }

    public bool IsFishUnlocked(FishData fish)
    {
        return fish != null && caughtFish.Contains(fish.name);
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
