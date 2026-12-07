using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level5Dialogue : MonoBehaviour
{
    public Dialogue_5 dialogueManager;
    private bool dialogueStarted = false;

    void OnTriggerEnter2D(Collider2D other)
    {
       if (other.tag == "Player" && dialogueStarted == false &&
    Vector2.Distance(other.transform.position, transform.position) <= 3f)
        {
            dialogueStarted = true;

            string[] dialogue = {
                "Dr. Evans: Alice has recovered. We should get moving.",

                "Atlas (Radio): Maya, can you hear me? Do you have any updates?",

                "Maya (Radio): Atlas! I'm sending you the coordinates of the survival point.",

                "Maya (Radio): It's at the train station. The last train leaves in three hours. You need to hurry!",

                "Atlas: Three hours? We won't make it there on foot.",

                "Alice: There's a broken-down car nearby. I'm a mechanic. I can fix it.",

                "Dr. Evans: Be careful! Zombies are surrounding us.",

                "Alice: Atlas, I need three car parts to get the car running again.",

                "Atlas: I'll collect the missing parts and fight off the zombies with my gun.",

                "Alice: Bring me the parts, and I'll get us out of here.",

                "Mission: Eliminate the zombies, collect all three car parts, and return to the car!"
            };

            dialogueManager.SetSentences(dialogue);
            dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
        }
    }
}