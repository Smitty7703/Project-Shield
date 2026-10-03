using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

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
    public UnityEvent OnStartGame;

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

    public async void AddScene(string scene)
    {
        await LoadSceneAsync(scene);
    }

    private async Task LoadSceneAsync(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        while (!asyncLoad.isDone)
        {
            await Task.Yield();
        }

        Debug.Log("Scene is loaded");
        Scene scene = SceneManager.GetSceneByName(sceneName);
        SetActiveScene(scene);
    }

    private void SetActiveScene(Scene scene)
    {
        SceneManager.SetActiveScene(scene);
        OnSceneChange?.Invoke(scene.name);
        if (scene.name == "Gameplay") OnStartGame?.Invoke();
    }

    public void RemoveScene(string scene)
    {
        SceneManager.UnloadSceneAsync(scene);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
