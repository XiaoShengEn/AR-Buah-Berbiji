using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackSound : MonoBehaviour
{
    public void MuteHandler(bool mute)
    {
        if(mute)
        {
            AudioListener.volume = 1;
        }
        else{
            AudioListener.volume = 0;
        }
    }
}   