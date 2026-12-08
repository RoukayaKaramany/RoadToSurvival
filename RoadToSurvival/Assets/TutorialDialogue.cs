using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialDialogue : MonoBehaviour
{
    public Dialogue_Tutorial dialogueManager;
    private bool dialogueStarted = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            dialogueStarted = true;

            string[] dialogue = {
                "Welcome, survivor! Before facing the zombies, let's learn the basic controls.",

                "Movement: Press the RIGHT ARROW key to move right. Try it now!",

                "Movement: Press the LEFT ARROW key to move left. Try moving backwards!",

                "Jumping: Press the UP ARROW key to jump. Use it to overcome obstacles in your path.",

                "Combat: Press the SPACEBAR to attack and damage zombies with your weapon.",

                "Survival Tip: Keep moving, avoid zombie attacks, and collect medical kits to restore your health.",

                "You're ready! Fight your way through the apocalypse and survive.","Go down the road the supermarket is near, Good luck, Atlas!"
            };

            dialogueManager.SetSentences(dialogue);
            dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
        }
    }
}