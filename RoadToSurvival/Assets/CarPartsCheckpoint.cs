using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarPartsCheckpoint : MonoBehaviour
{
    public Dialogue_5 dialogueManager;
    public Transform firstCheckpoint;
    public AudioSource audioSource;
    public AudioClip winningSound;

    private bool missionCompleted = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && missionCompleted == false)
        {
            if (PlayerStats2.carParts == 3)
            {
                missionCompleted = true;
                audioSource.PlayOneShot(winningSound);

                string[] dialogue = {
                    "Alice: Great! You collected all three car parts.",
                    "Alice: I can finally repair the car.",
                    "Mission Completed!"
                };

                dialogueManager.SetSentences(dialogue);
                dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
            }
            else
            {
                string[] dialogue = {
                    "Alice: Wait! We cannot escape yet.",
                    "Alice: You must collect all three car parts.",
                    "Car parts collected: " + PlayerStats2.carParts + "/3"
                };

                dialogueManager.SetSentences(dialogue);
                dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());

                other.transform.position = firstCheckpoint.position;
            }
        }
    }
}