using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable_5 : MonoBehaviour
{
    public AudioClip coin1;
    public AudioClip coin2;

    void OnTriggerEnter2D(Collider2D other){
        if(other.tag=="Player"){
            PlayerStats2.score++;
            AudioManager.Instance.PlayMusicSFX(coin1);
            Debug.Log("Score: "+PlayerStats2.score);
            Destroy(gameObject);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}