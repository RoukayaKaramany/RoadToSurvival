using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    
    public static AudioManager Instance;
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip BackGroundMusic;
    public AudioClip CoinPickUp;
    // Start is called before the first frame update
    void Start()
    {
     musicSource.clip=BackGroundMusic;
     musicSource.Play();   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Awake(){
        if(Instance == null){
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else Destroy(gameObject);
    }

    public void PlayMusicSFX(AudioClip clip){
        sfxSource.clip = clip;
        sfxSource.Play();
    }
    public void PlayMusic(AudioClip clip){
        musicSource.clip=clip;
        musicSource.Play();
    }
}
