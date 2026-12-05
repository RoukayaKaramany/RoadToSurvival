using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Lab 8 - Exercise #21 (Coin Counter)
// The lab updates the counter at the end of PlayerStats' Update(), but we are not allowed
// to change PlayerStats, so the same line lives in this small script on the Canvas instead.
public class HUDCounter : MonoBehaviour
{
    
    public TextMeshProUGUI supplyCounter;
    public int suppliesNeeded = 3;

    void Update()
    {
        
        supplyCounter.text = "Supplies: " + SupplyPickup.collected + " / " + suppliesNeeded;
    }
}
