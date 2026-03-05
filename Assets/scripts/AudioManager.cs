using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;


    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject); 
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

     public void PlayMusic(AudioClip newClip)
    {
        if (musicSource.clip == newClip)
            return;

        musicSource.clip = newClip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

        public void SetVolume(float volume)
    {
        musicSource.volume = volume;
    }

    public float GetVolume()
    {
        
        return musicSource.volume;
    }

  
}