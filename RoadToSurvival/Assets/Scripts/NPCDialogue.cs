using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lab 9 - Exercise #26 (NPC & Dialogue) - used for Dr. Evans
public class NPCDialogue : MonoBehaviour
{
    public Dialogue dialogueManager; //a variable that stores the Dialogue script that is attached to the Dialogue Manager gameObject

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player") //if the player is the one that triggers the collider, then
        {
            string[] dialogue = { "Dr. Evans: Wait! Don't swing that bat, I'm not one of them!",
                                  "Atlas: Who are you? I thought everyone around here was gone...",
                                  "Dr. Evans: I'm Doctor Evans. I was a surgeon at the city hospital.",
                                  "Dr. Evans: Listen, there is a survival group out there. They are getting people out of the city.",
                                  "Atlas: A survival group? How do we find them?",
                                  "Dr. Evans: We need a radio to contact them. There is a tech store down the street.",
                                  "Atlas: Then that's where we're going. Stay close behind me, Doc." }; //specify the dialogue between the player and the character

            dialogueManager.SetSentences(dialogue); //set the sentences array in the Dialogue script to above array
            dialogueManager.StartCoroutine(dialogueManager.TypeDialogue()); //start the coroutine of TypeDialogue(), which in turn starts the dialogue

            Destroy(GetComponent<BoxCollider2D>(), 5f); //destroys the NPC's triggered box collider so
                                                        //the player doesn't accidentally re-trigger the conversation
        }
    }
}
