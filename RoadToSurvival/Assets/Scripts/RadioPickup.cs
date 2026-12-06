using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RadioPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("Radio picked up!");
            Debug.Log("Score: " + PlayerStats.score);
            SceneManager.LoadScene(3);
        }
    }
}
