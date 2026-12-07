using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class NPCDialogue : MonoBehaviour
{
    public Dialogue dialogueManager; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player") 
        {
            string[] dialogue = { "Dr. Evans: Wait! Don't swing that bat, I'm not one of them!",
                                  "Atlas: Who are you? I thought everyone around here was gone...",
                                  "Dr. Evans: I'm Doctor Evans. I was a surgeon at the city hospital.",
                                  "Dr. Evans: Listen, there is a survival group out there. They are getting people out of the city.",
                                  "Atlas: A survival group? How do we find them?",
                                  "Dr. Evans: We need a radio to contact them. There is a tech store down the street.",
                                  "Atlas: Then that's where we're going. Stay close behind me, Doc." }; 

            dialogueManager.SetSentences(dialogue); 
            dialogueManager.StartCoroutine(dialogueManager.TypeDialogue()); 

            Destroy(GetComponent<BoxCollider2D>(), 5f); 
        }
    }
}
