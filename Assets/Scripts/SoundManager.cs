using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [SerializeField] Slider volumeSlider;

    public void Start()
    {
        DontDestroyOnLoad(volumeSlider);
    }
    public void ChangeVolume()
    {
        AudioListener.volume = volumeSlider.value;
        
    }

    
}