using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource uiSource;
    [Header("Music")]
    [SerializeField] private AudioClip[] musicTracks = new AudioClip[3];
    [Header("UI")]
    [SerializeField] private AudioClip buttonClip;

    private float _musicVolume = 0.02f;
    private float _globalVolume = 1f;

    public float MusicVolume => _musicVolume;
    public float GlobalVolume => _globalVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        ApplyVolumes();
    }

    private void OnDestroy() { if (Instance == this) Instance = null; }

    public void PlayOneShot(AudioSource source, AudioClip clip, float volume = 1f)
    {
        if (source != null && clip != null) source.PlayOneShot(clip, volume);
    }

    public void PlayTrack(int index)
    {
        if (musicSource == null || index < 0 || index >= musicTracks.Length || musicTracks[index] == null) return;
        musicSource.clip = musicTracks[index];
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic() { if (musicSource != null) musicSource.Stop(); }
    public void PlayButton() => PlayOneShot(uiSource, buttonClip);

    public void SetMusicVolume(float value)
    {
        _musicVolume = Mathf.Clamp01(value);
        ApplyVolumes();
    }

    public void SetGlobalVolume(float value)
    {
        _globalVolume = Mathf.Clamp01(value);
        ApplyVolumes();
    }

    private void ApplyVolumes()
    {
        if (musicSource != null) musicSource.volume = _musicVolume * _globalVolume;
        AudioListener.volume = _globalVolume;
    }
}
