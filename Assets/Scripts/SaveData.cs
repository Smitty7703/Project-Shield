using System;
using System.Collections.Generic;

[Serializable]
public class UpgradeSaveEntry
{
    public string upgradeId;
    public int stackCount;
}

[Serializable]
public class SaveData
{
    public int points;
    public int currency;
    public List<UpgradeSaveEntry> upgrades = new List<UpgradeSaveEntry>();
    public float musicVolume = 1f;
    public float sfxVolume = 1f;
}
