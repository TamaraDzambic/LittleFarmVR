
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Background")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip farmAmbience;

    [Header("Chicken Ambience")]
    [SerializeField] private ChickenAmbientSound chickenAmbientSound;

    [Header("UI")]
    [SerializeField] private AudioClip buttonSelect;
    [SerializeField] private AudioClip buttonClick;

    [Header("Orders")]
    [SerializeField] private AudioClip newOrder;
    [SerializeField] private AudioClip orderCompleted;

    [Header("Tools")]
    [SerializeField] private AudioClip toolPickup;
    [SerializeField] private AudioClip toolDrop;

    [Header("Items")]
    [SerializeField] private AudioClip itemPickup;
    [SerializeField] private AudioClip itemDeposit;

    [Header("Farming")]
    [SerializeField] private AudioClip planting;
    [SerializeField] private AudioClip watering;
    [SerializeField] private AudioClip feeding;
    [SerializeField] private AudioClip eggCollection;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)]
    private float musicVolume = 0.2f;

    [SerializeField, Range(0f, 1f)]
    private float ambienceVolume = 0.3f;

    [SerializeField, Range(0f, 1f)]
    private float sfxVolume = 0.7f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        ConfigureSource(musicSource, musicVolume, true);
        ConfigureSource(ambienceSource, ambienceVolume, true);
        ConfigureSource(sfxSource, sfxVolume, false);
    }

    private void ConfigureSource(
        AudioSource source,
        float volume,
        bool loop)
    {
        if (source == null)
            return;

        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        source.volume = volume;
    }

    // Called when the player starts the game.
    public void StartBackgroundAudio()
    {
        if (musicSource != null &&
            backgroundMusic != null &&
            !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }

        if (ambienceSource != null &&
            farmAmbience != null &&
            !ambienceSource.isPlaying)
        {
            ambienceSource.clip = farmAmbience;
            ambienceSource.Play();
        }

        if (chickenAmbientSound != null)
        {
            chickenAmbientSound.enabled = true;
        }
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    public void PlayButtonSelect() => PlaySFX(buttonSelect);
    public void PlayButtonClick() => PlaySFX(buttonClick);

    public void PlayNewOrder() => PlaySFX(newOrder);
    public void PlayOrderCompleted() => PlaySFX(orderCompleted);

    public void PlayToolPickup() => PlaySFX(toolPickup);
    public void PlayToolDrop() => PlaySFX(toolDrop);

    public void PlayItemPickup() => PlaySFX(itemPickup);
    public void PlayItemDeposit() => PlaySFX(itemDeposit);

    public void PlayPlanting() => PlaySFX(planting);
    public void PlayWatering() => PlaySFX(watering);
    public void PlayFeeding() => PlaySFX(feeding);
    public void PlayEggCollection() => PlaySFX(eggCollection);

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
