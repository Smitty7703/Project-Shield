using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    [Header("Core Refs")]
    [SerializeField] private AudioSource musicSource;

    [Header("Test Tracks")]
    [SerializeField] private AudioClip[] testTracks;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private int startTrackIndex = 0;

    [Header("Swell Settings")]
    [SerializeField] private AudioClip swellStinger;
    [SerializeField] private float swellVolume = 1f;

    private void Start()
    {
        if (playOnStart && testTracks.Length > 0)
        {
            PlayTrack(startTrackIndex);
        }
    }

    // -- basic playback --

    public void PlayTrack(int index)
    {
        if (index < 0 || index >= testTracks.Length)
        {
            Debug.LogWarning($"MusicManager: track index {index} out of range");
            return;
        }
        PlayTrack(testTracks[index]);
    }

    public void PlayTrack(AudioClip clip)
    {
        if (clip == null) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void Stop() => musicSource.Stop();
    public void Pause() => musicSource.Pause();
    public void Resume() => musicSource.UnPause();

    public void SetVolume(float volume) => musicSource.volume = Mathf.Clamp01(volume);

    // --- Milestone swells (hook this up to scoremanager later ---

    public void TriggerSwell()
    {
        if (swellStinger == null) return;

        //Plays on top of the ucrrent track withouut interrupting it
        musicSource.PlayOneShot(swellStinger, swellVolume);
    }

    // -- User uploaded audio (for later) ---

    public void LoadAndPlayFromFile(string filePath)
    {
        StartCoroutine(LoadClipRoutine(filePath));
    }

    private IEnumerator LoadClipRoutine(string filePath)
    {
        string url = "file://" + filePath;
        AudioType audioType = GetAudioTypeFromExtension(filePath);

        using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(url, audioType))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"MusicManager: failed to load user audio - {request.error}");
                yield break;
            }

            AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
            PlayTrack(clip);
        }
    }

    private AudioType GetAudioTypeFromExtension(string path)
    {
        string ext = System.IO.Path.GetExtension(path).ToLowerInvariant();

        switch (ext)
        {
            case ".mp3": return AudioType.MPEG;
            case ".wav": return AudioType.WAV;
            case ".ogg": return AudioType.OGGVORBIS;
            default: return AudioType.UNKNOWN;
        }
    }
}
