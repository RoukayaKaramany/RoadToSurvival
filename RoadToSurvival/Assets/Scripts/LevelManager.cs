using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject currentCheckpoint;
    public WeaponMode currentWeaponMode;
    void Start()
    {
        currentCheckpoint = null;
        setWeaponMode();
    }

    public void RespawnPlayer()
    {
        FindObjectOfType<PlayerController>().transform.position = currentCheckpoint.transform.position;
        FindObjectOfType<PlayerStats>().ComeBackToLife();
    }

    public void setWeaponMode()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.SetWeaponMode(currentWeaponMode);
        }
    }
    public enum WeaponMode
    {
        Bat,
        Gun
    }
}
