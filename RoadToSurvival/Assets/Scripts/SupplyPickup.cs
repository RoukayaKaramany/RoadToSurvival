using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Same idea as collectHeart from Lab 7 - Exercise #19/#20:
// a mandatory item the player must pick up before he can leave the level.
// Level 1 has 3 supplies, so instead of a bool (hasHeart) we count them.
public class SupplyPickup : MonoBehaviour
{
    public static int collected = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            collected++;
            Debug.Log("Supplies: " + collected);
            Destroy(gameObject);
        }
    }
}
