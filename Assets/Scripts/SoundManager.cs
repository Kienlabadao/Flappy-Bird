using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class SoundManager : MonoBehaviour {
    public static SoundManager Instance { get; private set; }

    private const string PLAYER_PREFS_SOUND_EFFECTS_VOLUME = "SoundEffectsVolume";
    private const int MAX_VOLUME = 10;

    public event EventHandler OnVolumeChanged;

    [SerializeField] private AudioClipRefsSO audioClipRefsSO;
    [SerializeField] private int defaultVolume = 5;

    private int volume;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        volume = PlayerPrefs.GetInt(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, defaultVolume);
    }

    public void PlayBirdFlapSound() {
        AudioSource.PlayClipAtPoint(audioClipRefsSO.flap, Camera.main.transform.position, GetVolumeNormalized());
    }

    public void PlayBirdCrashSound() {
        AudioSource.PlayClipAtPoint(audioClipRefsSO.hit, Camera.main.transform.position, GetVolumeNormalized());
    }

    public void PlayScoreSound() {
        AudioSource.PlayClipAtPoint(audioClipRefsSO.score, Camera.main.transform.position, GetVolumeNormalized());
    }

    public void PlayScreenSwooshSound() {
        AudioSource.PlayClipAtPoint(audioClipRefsSO.screenSwoosh, Camera.main.transform.position, GetVolumeNormalized());
    }

    public void PlayBirdFallSound() {
        AudioSource.PlayClipAtPoint(audioClipRefsSO.fall, Camera.main.transform.position, GetVolumeNormalized());
    }

    public void ChangeVolume(int newVolume) {
        // 10 mod 10 = 0 so add 1 to ge volume as max
        volume = newVolume % (MAX_VOLUME + 1);

        PlayerPrefs.SetInt(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, volume);
        PlayerPrefs.Save();

        OnVolumeChanged?.Invoke(this, EventArgs.Empty);
    }

    public int GetVolume() {
        return volume;
    }

    public float GetVolumeNormalized() {
        return ((float)volume) / MAX_VOLUME;
    }
}
