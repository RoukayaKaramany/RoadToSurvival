using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedKitPickup2 : MonoBehaviour
{
    public AudioClip medkit1;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            PlayerStats2 playerStats = other.GetComponent<PlayerStats2>();

            if (playerStats.health < playerStats.maxHealth)
            {
                playerStats.RestoreHealth();
                AudioManager.Instance.PlayMusicSFX(medkit1);
                Debug.Log("Medkit used! Health: " + playerStats.health.ToString());
                Destroy(gameObject);
            }
        }
    }
}
