using UnityEngine;

public class PlaySoundOnScan : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public bool IsPlaying()
    {
        return audioSource.isPlaying;
    }

    public void StopSound()
    {
        audioSource.Stop();
    }

    public void PlaySound()
    {
        audioSource.Play();
    }
}

