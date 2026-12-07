using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterLevel2 : MonoBehaviour
{
    public int suppliesNeeded = 3;

    void Start()
    {
       
        SupplyPickup.collected = 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && SupplyPickup.collected >= suppliesNeeded)
        {
            SceneManager.LoadScene(2); 
           
        }
        else if (other.tag == "Player")
        {
            Debug.Log("Collect all the supplies first!");
            LevelManager levelManager = FindObjectOfType<LevelManager>();
            if (levelManager.currentCheckpoint != null)
            {
                levelManager.RespawnPlayer();
            }
        }
    }
}
