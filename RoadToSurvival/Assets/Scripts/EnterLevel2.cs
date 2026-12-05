using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Lab 7 - Exercise #20 (EntrytoLevel2)
// The player can only move on to level 2 if he collected all the supplies.
// If not, he respawns at the last checkpoint.
public class EnterLevel2 : MonoBehaviour
{
    public int suppliesNeeded = 3;

    void Start()
    {
        // the level starts with no supplies collected (also needed when the scene restarts after dying)
        SupplyPickup.collected = 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && SupplyPickup.collected >= suppliesNeeded)
        {
            SceneManager.LoadScene(2); // level_2 is number 2 in File > Build Settings
            //Debug.Log("Score: " + Collectable.score);
        }
        else if (other.tag == "Player")
        {
            Debug.Log("Collect all the supplies first!");
            LevelManager levelManager = FindObjectOfType<LevelManager>();
            if (levelManager.currentCheckpoint != null) // (added) only respawn if a checkpoint was reached, otherwise RespawnPlayer() gives an error
            {
                levelManager.RespawnPlayer();
            }
        }
    }
}
