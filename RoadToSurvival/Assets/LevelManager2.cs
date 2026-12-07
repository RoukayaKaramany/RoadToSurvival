using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager2 : MonoBehaviour
{
    public GameObject currentCheckpoint;
    private Vector3 startPosition;

    void Start()
    {
        currentCheckpoint = null;

        startPosition = GameObject.FindGameObjectWithTag("Player")
                        .transform.position;
    }

    public void RespawnPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (currentCheckpoint != null)
        {
            player.transform.position = currentCheckpoint.transform.position;
        }
        else
        {
            player.transform.position = startPosition;
        }

        if (player.GetComponent<PlayerStats2>() != null)
        {
            player.GetComponent<PlayerStats2>().ComeBackToLife();
        }
        else if (player.GetComponent<PlayerStats2>() != null)
        {
            player.GetComponent<PlayerStats2>().ComeBackToLife();
        }
    }
}