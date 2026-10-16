using System.Collections;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System;

[CreateAssetMenu(fileName = "GameActions", menuName = "Events/GameActions")]
public class GameActionsSO : ScriptableObject
{
    [SerializeField] private SaveLoad saveScript;
    [SerializeField] private Stat score;
    [SerializeField] private Stat currency;
    [SerializeField] private InventoryData inventory;
    [SerializeField] private UpgradeDatabase upgradeDatabase;
    public SaveData currentSaveData;

    public UnityEvent<SaveData> OnGameLoad;
    public UnityEvent<string> OnSceneChange;
    public UnityEvent OnStartGameCountdown;
    public UnityEvent OnStartGame;


    #region Save/Load
    public void Save()
    {
        SaveData save = new SaveData((int)score.value, (int)currency.value, inventory.slots, upgradeDatabase.upgrades);
        saveScript.Save(save);
        currentSaveData = save;
    }

    public void Load()
    {
        SaveData load = saveScript.Load();
        OnGameLoad?.Invoke(load);
    }

    public void LoadEmpty()
    {
        SaveData load = saveScript.LoadEmpty();
        OnGameLoad?.Invoke(load);
    }

    public void DeleteSave()
    {
        saveScript.DeleteCurrentSave();
    }
    #endregion

    #region SceneChanging
    public void ChangeScene(string scene)
    {
        SetActiveScene(scene);
    }

    private void SetActiveScene(string scene)
    {
        Debug.Log($"SetActiveScene({scene}) called.");
        OnSceneChange?.Invoke(scene);
        if (scene == "Gameplay") OnStartGameCountdown?.Invoke();
    }
    #endregion

    public void ExitGame()
    {
        Application.Quit();
    }
}
