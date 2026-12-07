using System.Collections;
using System.Collections.Generic;
using UnityEngine;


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
