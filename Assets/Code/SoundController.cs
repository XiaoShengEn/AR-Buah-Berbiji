using UnityEngine;
using UnityEngine.UI;

public class SoundController : MonoBehaviour
{
    public Button stopSoundButton; 
    private PlaySoundOnScan currentPlayingSound;

    void Start()
    {
        if (stopSoundButton != null)
        {
            stopSoundButton.onClick.AddListener(ToggleSound);
        }
    }

    public void SetCurrentPlayingSound(PlaySoundOnScan playSoundScript)
    {
        currentPlayingSound = playSoundScript;
    }

    public void ToggleSound()
    {
        if (currentPlayingSound != null)
        {
            if (currentPlayingSound.IsPlaying())
            {
                currentPlayingSound.StopSound();
            }
            else
            {
                currentPlayingSound.PlaySound();
            }
        }
    }
}

