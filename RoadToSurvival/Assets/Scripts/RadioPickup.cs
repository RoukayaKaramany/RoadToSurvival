using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RadioPickup : MonoBehaviour
{
    public Dialogue dialogueManager;
    public int coinsToCollect = 7;
    private int scoreAtStart;
    private bool radioTaken = false;
    private PlayerStats playerStats;
    public AudioSource audioSource;
    public AudioClip winningSound;
    void Start()
    {
        scoreAtStart = PlayerStats.score;
    }

    void Update()
    {
        if (playerStats != null && playerStats.isTalking == true && dialogueManager.dialogueBox.activeSelf == false)
        {
            playerStats.isTalking = false;

            if (radioTaken == true)
            {
                audioSource.PlayOneShot(winningSound);
                SceneManager.LoadScene(5);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && radioTaken == false)
        {
            playerStats = other.GetComponent<PlayerStats>();
            playerStats.isTalking = true;

            int coinsCollected = PlayerStats.score - scoreAtStart;

            if (coinsCollected >= coinsToCollect)
            {
                string[] dialogue = { "Atlas: The radio still works... Hello? Is anyone out there?",
                                      "Maya: Hello? I can hear you! Who is this?",
                                      "Atlas: My name is Atlas. I'm still alive, but the streets are full of them.",
                                      "Maya: Atlas, I'm Maya. I'm with the survival group. We've been waiting for someone to answer.",
                                      "Maya: Keep this radio with you. From where we are, I can see the roads.",
                                      "Maya: I'll guide you to safety, one street at a time. Just listen to my voice.",
                                      "Atlas: Alright, Maya. Tell me where to go.",
                                      "Maya: Head out now, and stay alive. I'll be with you the whole way." };

                dialogueManager.SetSentences(dialogue);
                dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());

                radioTaken = true;
                GetComponent<SpriteRenderer>().enabled = false;
            }
            else
            {
                string[] dialogue = { "Atlas: I can't leave yet. I still need to collect all the coins on this street." };

                dialogueManager.SetSentences(dialogue);
                dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
            }
        }
    }
}
