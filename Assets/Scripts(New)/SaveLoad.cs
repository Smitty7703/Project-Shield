using NUnit.Framework;
using System.IO;
using UnityEngine;
using System.Collections.Generic;
using System;

[System.Serializable]
public class SaveData
{
    public int score = 0;
    public int currency = 0;
    public List<InventorySlot> inventorySlots;
    public List<UpgradeData> upgrades;
    public SaveData(int score, int currency, List<InventorySlot> inventorySlots, List<UpgradeData> upgrades)
    {
        this.score = score;
        this.currency = currency;
        this.inventorySlots = inventorySlots;
        this.upgrades = upgrades;
    }
    public SaveData() { }
}

[CreateAssetMenu(fileName = "SaveSystem", menuName = "Events/SaveSystem")]
public class SaveLoad : ScriptableObject
{
    [SerializeField] private UpgradeDatabase upgradeDB;
    private string filePath;

    private void Awake()
    {
        filePath = Path.Combine(Application.persistentDataPath, "savegame.json");
    }

    public bool Save(SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);

            File.WriteAllText(filePath, json);
            Debug.Log($"Game saved to: {filePath}.");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to save game: {e.Message}");
            return false;
        }
    }

    public SaveData Load()
    {
        if (!File.Exists(filePath))
        {
            Debug.LogWarning("Save file not found. Returning new data instance.");
            return new SaveData();
        }

        try
        {
            string json = File.ReadAllText(filePath);

            SaveData data = JsonUtility.FromJson<SaveData>(json);
            Debug.Log("Game successfully loaded.");
            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load game: {e.Message}");
            return null;
        }
    }

    public SaveData LoadEmpty()
    {
        SaveData data = new SaveData();
        data.upgrades = upgradeDB.defaultUpgradeData;
        return data;
    }

    public void DeleteCurrentSave()
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            else
            {
                Debug.LogWarning($"No save file found at: {filePath}");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to delete save file: {ex.Message}");
        }
    }
}
