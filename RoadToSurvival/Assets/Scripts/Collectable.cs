using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lab 7 - Exercise #19 (Item Pickup)
// The lab puts "score" inside PlayerStats, but we are not allowed to change PlayerStats,
// so the static score lives here instead. It still carries over to the next level.
// (The lab's AudioManager sound line is left out because the project has no AudioManager yet.)
public class Collectable : MonoBehaviour
{
    public static int score = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            score++;
            Debug.Log("Score: " + score);
            Destroy(gameObject);
        }
    }
}
