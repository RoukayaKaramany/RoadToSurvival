using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CarPart : MonoBehaviour
{
    public AudioClip carpart1;
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            PlayerStats2.carParts++;
             AudioManager.Instance.PlayMusicSFX(carpart1);
            Destroy(gameObject);
        }
    }
}