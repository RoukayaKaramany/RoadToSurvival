using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Volume : MonoBehaviour
{
    private Slider volumeSlider;

    private void Awake()
    {
        volumeSlider = GetComponent<Slider>();
    }

    public void setVolume(float volume)
    {
        AudioListener.volume = Mathf.Clamp01(volume);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
   
        if (volumeSlider != null)
        {
            setVolume(volumeSlider.value);
        }
    }
}
