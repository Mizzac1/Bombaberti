using UnityEngine;
/// <summary>
/// Music-Logik wurde mithilfe von Claude AI implementiert.
/// </summary>
public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    private AudioSource audioSource;
    private AudioClip currentClip;
    private float currentVolume;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.loop = true;
        currentVolume = audioSource.volume;
    }

    public void ChangeBgMusic(AudioClip newMusic)
    {
        if (currentClip == newMusic)
        {
            return;
        }
        currentClip = newMusic;



        if (currentClip != null)
        {
            audioSource.Stop();
            audioSource.clip = currentClip;
            audioSource.Play();
        } 
    }

    public void ToggleMusic()
    {
        if (audioSource.isPlaying)
        {
            currentVolume = audioSource.volume;
            audioSource.volume = 0;
            audioSource.Pause();
        }
        else
        {
            audioSource.Stop();
            audioSource.volume = currentVolume;
            audioSource.Play();
        }
    }

    public void SetVolume(float volume)
    {
        if (audioSource != null)
        {
            audioSource.volume = volume;
            currentVolume = volume;
        }
    }
}
