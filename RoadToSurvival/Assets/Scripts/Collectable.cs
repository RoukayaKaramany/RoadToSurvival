using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour
{
   public AudioClip coin;
 // Start is called before the first frame update
    void OnTriggerEnter2D(Collider2D other){
        if (other.tag=="Player"){
            PlayerStats.score++;
            AudioManager.Instance.PlayMusicSFX(coin);
            Debug.Log("Score:"+PlayerStats.score);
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
