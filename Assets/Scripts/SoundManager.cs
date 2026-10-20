using System;
using UnityEngine;

public class SoundManager : MonoBehaviour {
    public static SoundManager Instance { get; private set; }

    private const int MAX_VOLUME = 10;

    public event EventHandler OnVolumeChanged;

    [SerializeField] private AudioClipRefsSO audioClipRefsSO;
    [SerializeField] private int defaultVolume = 5;

    private int volume;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one SoundManager instance!");
        }
        Instance = this;

        volume = defaultVolume;
    }

    private void Start() {
        Bird.Instance.OnPipePassed += Bird_OnPipePassed;
        Bird.Instance.OnBirdCrashed += Bird_OnBirdCrashed;
        Bird.Instance.OnBirdFlapped += Bird_OnBirdFlapped;
    }

    private void OnDestroy() {
        Bird.Instance.OnPipePassed -= Bird_OnPipePassed;
        Bird.Instance.OnBirdCrashed -= Bird_OnBirdCrashed;
        Bird.Instance.OnBirdFlapped -= Bird_OnBirdFlapped;
    }

    private void Bird_OnBirdFlapped(object sender, EventArgs e) {
        AudioSource.PlayClipAtPoint(audioClipRefsSO.flap, Camera.main.transform.position, GetVolumeNormalized());
    }

    private void Bird_OnBirdCrashed(object sender, EventArgs e) {
        AudioSource.PlayClipAtPoint(audioClipRefsSO.hit, Camera.main.transform.position, GetVolumeNormalized());
    }

    private void Bird_OnPipePassed(object sender, EventArgs e) {
        AudioSource.PlayClipAtPoint(audioClipRefsSO.score, Camera.main.transform.position, GetVolumeNormalized());
    }

    public void ChangeVolume() {
        volume = (volume + 1) % MAX_VOLUME;

        OnVolumeChanged?.Invoke(this, EventArgs.Empty);
    }

    public int GetVolume() {
        return volume;
    }

    public float GetVolumeNormalized() {
        return ((float)volume) / MAX_VOLUME;
    }
}
