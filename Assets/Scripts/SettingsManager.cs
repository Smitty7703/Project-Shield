using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [SerializeField] private MusicManager musicManager; // reuses the volume hook already built into MusicManager

    public float MusicVolume { get; private set; } = 1f;
    public float SfxVolume { get; private set; } = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);
        if (musicManager != null)
            musicManager.SetVolume(MusicVolume);
    }

    public void SetSfxVolume(float volume)
    {
        SfxVolume = Mathf.Clamp01(volume);
        // Hook this into your SFX AudioSource or mixer once one exists
    }

    public void LoadFromSave(float musicVolume, float sfxVolume)
    {
        SetMusicVolume(musicVolume);
        SetSfxVolume(sfxVolume);
    }
}
