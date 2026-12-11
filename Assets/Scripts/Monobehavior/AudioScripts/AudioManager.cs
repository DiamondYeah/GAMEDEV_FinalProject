using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using static UnityEngine.Windows.WebCam.VideoCapture;

public class AudioManager : MonoBehaviour
{
    // List of possible source types
    public enum PossibleAudios
    {
        BackgroundMusic,
        Shoot,
        Melee,
        Jump,
        Possess,
        Unpossess,
        DoorToggle,
        ButtonPress,
        Hit,
    }

    // List of possible source types
    public enum PossibleSources
    {
        Player,
        Enemy,
        World,
        Background
    }

    [Serializable]
    public class AudioClips
    {
        public PossibleAudios audios;
        public AudioStats audioStats;
    }

    [Serializable]
    public class AudioPlayers
    {
        public PossibleSources sources;
        public AudioSource source;
    }

    [Header("Audios")]
    [SerializeField]
    [Tooltip("List of audio clips that are not attached to any any object to be played when a certain event occurs")]
    private List<AudioClips> audioClips = new List<AudioClips>();

    [Space(14)]

    [Header("Sources")]
    [SerializeField]
    [Tooltip("List of audio sources with their names as a reference when called when a certain event occurs")]
    private List<AudioPlayers> audioPlayers = new List<AudioPlayers>();

    [Space(14)]

    [Header("Volume")]
    [SerializeField, Tooltip("Audio Mixer that will have its volume adjusted when playing audio")]
    private AudioMixer mixer;
    [SerializeField, Tooltip("Parameter to be adjusted in audio mixer")]
    private string mixerMasterParam = "Volume";
    [SerializeField, Tooltip("Volume setting type from the SettingsMenuUI that will adjust volume")]
    private string volumeSaveKey = "Volume";

    // References for looking up clips and sources
    private Dictionary<PossibleAudios, AudioStats> clipLookupRef = new Dictionary<PossibleAudios, AudioStats>();
    private Dictionary<PossibleSources, AudioSource> sourceLookupRef = new Dictionary<PossibleSources, AudioSource>();


    // Singleton Instance of MonitorErrorManager that can be referenced
    public static AudioManager Instance { get; private set; }

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        // Create a singleton manager by making sure only one instance exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Fill out dictionaries
        foreach(AudioClips clip in audioClips)
        {
            clipLookupRef[clip.audios] = clip.audioStats;
        }

        foreach (AudioPlayers player in audioPlayers)
        {
            sourceLookupRef[player.sources] = player.source;
        }
    }

    // Add events to be observed when active
    private void OnEnable()
    {

    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ApplySavedVolume();
        // Play background music at start
        PlayBackgroundAudio(PossibleAudios.BackgroundMusic);
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Method applies the saved slider value to the volume mixer so that the mixer values is correct on scene load
    private void ApplySavedVolume()
    {
        if(mixer == null)
        {
            return;
        }

        float value = PlayerPrefs.GetFloat(volumeSaveKey, 1f);
        mixer.SetFloat(mixerMasterParam, Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f); // Convert linear 0-1 scale to logarithmic decibels of -80db to 0db
    }

    // Method specifically plays background music by using Play to overwrite previous audio rather than play concurrently
    private void PlayBackgroundAudio(PossibleAudios audios)
    {
        if (!clipLookupRef.TryGetValue(audios, out AudioStats stats) || !sourceLookupRef.TryGetValue(PossibleSources.Background, out AudioSource source) || stats.audio == null)
        {
            return;
        }

        source.clip = stats.audio;
        source.volume = stats.getRandomVolume();
        source.pitch = stats.getRandomPitch();
        source.maxDistance = stats.getMaxSoundDistance();
        source.loop = stats.getIsLooping();

        source.Play();
    }

    // Method plays passed audio to source (with adjusted stats from AudioStats) passed to parameter. Uses PlayOneShots to avoid overwriting playing audio
    public void PlayAudio(PossibleAudios audios, PossibleSources source)
    {
        // Don't continue if source or audio clip is null
        if (!clipLookupRef.TryGetValue(audios, out AudioStats stats) || !sourceLookupRef.TryGetValue(source, out AudioSource sourceVal) || stats.audio == null)
        {
            return;
        }

        sourceVal.volume = stats.getRandomVolume();
        sourceVal.pitch = stats.getRandomPitch();
        sourceVal.maxDistance = stats.getMaxSoundDistance();
        sourceVal.loop = stats.getIsLooping();

        sourceVal.PlayOneShot(stats.audio);
    }

    // Method plays passed audio to a custom source (with adjusted stats from AudioStats) passed to parameter. Uses PlayOneShots to avoid overwriting playing audio
    public void PlayAudioFromCustomSource(PossibleAudios audios, AudioSource source)
    {
        // Don't continue if source or audio clip is null
        if (!clipLookupRef.TryGetValue(audios, out AudioStats stats) || stats.audio == null)
        {
            return;
        }

        source.volume = stats.getRandomVolume();
        source.pitch = stats.getRandomPitch();
        source.maxDistance = stats.getMaxSoundDistance();
        source.loop = stats.getIsLooping();

        source.PlayOneShot(stats.audio);
    }



    // Method plays audio from source that can be stopped by setting stopAudio to true in parameter
    public void PlayStoppableAudio(PossibleAudios audios, PossibleSources source, bool stopAudio = false)
    {
        // Don't continue if source or audio clip is null
        if (!clipLookupRef.TryGetValue(audios, out AudioStats stats) || !sourceLookupRef.TryGetValue(source, out AudioSource sourceVal) || stats.audio == null)
        {
            return;
        }

        sourceVal.clip = stats.audio;
        sourceVal.volume = stats.getRandomVolume();
        sourceVal.pitch = stats.getRandomPitch();
        sourceVal.maxDistance = stats.getMaxSoundDistance();
        sourceVal.loop = stats.getIsLooping();

        if (stopAudio)
        {
            sourceVal.Stop();
            return;
        }

        sourceVal.Play();
    }
}
