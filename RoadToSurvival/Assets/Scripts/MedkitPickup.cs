using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedkitPickup : MonoBehaviour
{
    public AudioClip MedicalKitPickUp;


  void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            PlayerStats playerStats = other.GetComponent<PlayerStats>();

            if (playerStats.health < playerStats.maxHealth)
            {
                playerStats.RestoreHealth();
                AudioManager.Instance.PlayMusicSFX(MedicalKitPickUp);
                Debug.Log("Medkit used! Health: " + playerStats.health.ToString());
                Destroy(gameObject);
            }
        }
    }
}
