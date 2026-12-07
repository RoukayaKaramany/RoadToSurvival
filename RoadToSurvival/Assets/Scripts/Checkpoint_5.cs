using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint_5 : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<LevelManager2>().currentCheckpoint = this.gameObject;
            Debug.Log("Checkpoint reached: " + gameObject.name);
        }
    }
}
