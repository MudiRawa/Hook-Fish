using UnityEngine;
using System;

public class FishingState : MonoBehaviour
{
    public bool IsFishing { get; private set; }
    public FishData CurrentFish { get; private set; }
    public Transform CurrentFishObject { get; private set; }
    public float CurrentFishSize { get; private set; }
    public static FishData LastCaughtFish { get; private set; }
    public static float LastCaughtFishSize { get; private set; }
    [Header("Catch VFX")]
    public GameObject catchVFXPrefab;
    public GameObject fishTrailPrefab;

    public void StartFishing(FishData fish, Transform fishObject)
    {
        if (IsFishing)
            return;

        IsFishing = true;

        CurrentFish = fish;
        CurrentFishObject = fishObject;

        // =====================================================
        // CATCH VFX
        // =====================================================


        if(fishTrailPrefab != null)
        {
            GameObject trail = Instantiate(fishTrailPrefab, fishObject.position, Quaternion.Euler(0f, 0f, 0f));
            trail.transform.SetParent(fishObject);
            trail.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            trail.transform.localScale = new Vector3 (0.3f, 0.3f, 0.3f);
            trail.transform.localPosition = new Vector3(0f, 0f, 0f);
        }

        if (catchVFXPrefab != null)
        {
            GameObject vfx = Instantiate(catchVFXPrefab, fishObject.position, Quaternion.identity);

            Destroy(vfx, 2f);
        }
        // =====================================================
        // AMBIL UKURAN IKAN
        // =====================================================

        FishMovement fishMovement =
            fishObject.GetComponent<FishMovement>();

        if (fishMovement != null)
        {
            CurrentFishSize =
                fishMovement.currentSizeMultiplier;
        }
        else
        {
            CurrentFishSize = 1f;

            Debug.LogWarning(
                "FishMovement tidak ditemukan pada ikan."
            );
        }

        // Hapus hasil tangkapan sebelumnya
        LastCaughtFish = null;
        LastCaughtFishSize = 0f;

        Debug.Log("Ikan menyambar: " + fish.fishName + " | Size: " + CurrentFishSize.ToString("F2") + "x");
    }

    public void CatchFish()
    {
        if (CurrentFish == null)
            return;

        LastCaughtFish = CurrentFish;
        LastCaughtFishSize = CurrentFishSize;

        // Simpan ikan ke Encyclopedia
        string saveKey = "FishUnlocked_" + CurrentFish.name;

        PlayerPrefs.SetInt(saveKey, 1);
        PlayerPrefs.Save();

        Debug.Log("Ikan berhasil di-unlock: " + CurrentFish.fishName);

        Debug.Log(
            "Ikan berhasil ditangkap: " +
            LastCaughtFish.fishName +
            " | Size: " +
            LastCaughtFishSize.ToString("F2") +
            "x"
        );
    }

    public void EndFishing()
    {
        IsFishing = false;

        CurrentFish = null;
        CurrentFishObject = null;
        CurrentFishSize = 0f;
    }

    public static void ClearLastCaughtFish()
    {
        LastCaughtFish = null;
        LastCaughtFishSize = 0f;
    }
}