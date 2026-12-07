using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunPickup : MonoBehaviour
{

    public AudioClip CollectingSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            AudioManager.Instance.PlayMusicSFX(CollectingSound);
            Debug.Log("Atlas collected the gun!");

            Destroy(gameObject);
        }
    }
}

