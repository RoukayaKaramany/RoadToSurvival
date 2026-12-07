using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class HUDCounter : MonoBehaviour
{
    
    public TextMeshProUGUI supplyCounter;
    public int suppliesNeeded = 3;

    void Update()
    {
        
        supplyCounter.text = "Supplies: " + SupplyPickup.collected + " / " + suppliesNeeded;
    }
}
