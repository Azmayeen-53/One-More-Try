using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;
    private AudioSource audioSource;

    private void Awake()
    {
        if(instance !=null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance =this;
        audioSource =GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }

    public void ToggleMusic()
    {
        audioSource.mute =!audioSource.mute;
    }

    public bool IsMusicMuted()
    {
        return audioSource.mute;
    }
}
