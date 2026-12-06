using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    public AudioClip coin1;
    public AudioClip coin2;

    void OnTriggerEnter2D(Collider2D other){
        if(other.tag=="Player"){
            PlayerStats2.score++;
            AudioManager.Instance.PlayRandomSFX(coin1,coin2);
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