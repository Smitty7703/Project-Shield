using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private const string SaveFileName = "savegame.json";

    private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    public static bool HasSaveFile()
    {
        return File.Exists(SavePath);
    }

    public static void Save()
    {
        SaveData data = new SaveData
        {
            points = ScoreManager.Instance.Score,
            currency = CurrencyManager.Instance.Currency,
            upgrades = UpgradeManager.Instance.GetSaveEntries(),
            musicVolume = SettingsManager.Instance.MusicVolume,
            sfxVolume = SettingsManager.Instance.SfxVolume
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);

        Debug.Log($"Game saved to {SavePath}");
    }

    public static void Load()
    {
        if (!HasSaveFile())
        {
            Debug.LogWarning("No save file found.");
            return;
        }

        string json = File.ReadAllText(SavePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        UpgradeManager.Instance.LoadFromSave(data.currency, data.upgrades);
        SettingsManager.Instance.LoadFromSave(data.musicVolume, data.sfxVolume);
        ScoreManager.Instance.SetScore(data.points);

        Debug.Log("Game loaded.");
    }
}
