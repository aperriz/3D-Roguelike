using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class AudioManager : MonoBehaviour
{
    private static float sfxVolume = 0.5f;
    private static float musicVolume = 0.5f;
    private static float masterVolume = 0.5f;

    public static float SfxVolume
    {
        get => sfxVolume;
        set
        {
            sfxVolume = value;
        }
    }

    public static float MusicVolume
    {
        get => musicVolume;
        set
        {
            musicVolume = value;
            if (instance != null)
            {
                if(instance.musicSource != null)
                    instance.musicSource.volume = musicVolume * masterVolume;
            }
        }
    }

    public static float MasterVolume
    {
        get => masterVolume;
        set
        {
            masterVolume = value;
            if (instance != null)
            {
                if (instance.musicSource != null)
                    instance.musicSource.volume = musicVolume * masterVolume;
            }
        }
    }

    public static AudioManager instance;

    private AudioSource musicSource;
    private AudioClip[] musicChoices;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        Application.runInBackground = true;
    }

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
        musicSource = GetComponent<AudioSource>();
        musicChoices = Addressables.LoadAssetsAsync<AudioClip>("Music", null).WaitForCompletion().ToArray();

        foreach (var clip in musicChoices)
        {
            Debug.Log($"Loaded music clip: {clip.name}");
        }

        StartCoroutine(PlayMusic());
    }

    private IEnumerator PlayMusic()
    {
        musicSource.loop = false;
        int index = Random.Range(0, musicChoices.Length);

        while (true)
        {
            musicSource.clip = musicChoices[index % musicChoices.Length];
            musicSource.volume = MusicVolume * MasterVolume;
            musicSource.Play();

            yield return new WaitUntil(() => !musicSource.isPlaying);
            index++;
        }
    }
}
