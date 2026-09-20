using UnityEngine;

public class SaveLoadButtonUI : MonoBehaviour
{
    public void OnSaveButtonPressed()
    {
        SaveSystem.Save();
    }

    public void OnLoadButtonPressed()
    {
        SaveSystem.Load();
    }
}
