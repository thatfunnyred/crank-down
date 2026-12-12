using UnityEngine;

public class SoundBehaviour : MonoBehaviour
{
    public static SoundBehaviour Instance {get; private set;}

    [Header("References")]
    [SerializeField] private AudioSource musicSource;

    private float musicVolume;
    private float soundVolume;

    private void Awake()
    {
        if(Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
    
        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        musicVolume = PlayerPrefs.GetFloat("musicVolume", 0.07f);
        PlayerPrefs.Save();

        musicSource.volume = musicVolume;
    }

    public float getMusicVolume()
    {
        return musicVolume;
    }

    public void setMusicVolume(float value)
    {
        musicVolume = value;
        PlayerPrefs.SetFloat("musicVolume", value);
        PlayerPrefs.Save();

        musicSource.volume = value;
    }

    public void PlayMusic()
    {
        musicSource.Play();
    }
}
