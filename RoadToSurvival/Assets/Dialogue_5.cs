using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dialogue_5 : MonoBehaviour
{
  
    public TextMeshProUGUI textDisplay;
    private string[] dialogueSentences;
    private int index = 0;
    public float typingSpeed;
    public GameObject continueButton;
    public GameObject dialogueBox;
    public Rigidbody2D playerRB;
    private Animator playerAnim;
    private PlayerController2 playerController;

   void Start()
{
    dialogueBox.SetActive(false);
    continueButton.SetActive(false);

    playerAnim = playerRB.GetComponent<Animator>();
    playerController = playerRB.GetComponent<PlayerController2>();
}

    public void SetSentences(string[] sentences)
    {
        this.dialogueSentences = sentences;
    }

    public IEnumerator TypeDialogue()
{
    dialogueBox.SetActive(true);

    if (playerController != null)
    {
        playerController.enabled = false;
    }

    playerRB.velocity = Vector2.zero;

    playerRB.constraints = RigidbodyConstraints2D.FreezePositionX |
                           RigidbodyConstraints2D.FreezePositionY |
                           RigidbodyConstraints2D.FreezeRotation;

    if (playerAnim != null)
    {
        playerAnim.SetFloat("Speed", 0);
        playerAnim.Play("AtlasGun_Idle");
    }

    foreach (char letter in dialogueSentences[index].ToCharArray())
    {
        textDisplay.text += letter;

        yield return new WaitForSeconds(typingSpeed);

        if (textDisplay.text == dialogueSentences[index])
        {
            continueButton.SetActive(true);
        }
    }
}

    public void NextSentence()
{
    continueButton.SetActive(false);

    if (index < dialogueSentences.Length - 1)
    {
        index++;
        textDisplay.text = "";
        StartCoroutine(TypeDialogue());
    }
    else
    {
        textDisplay.text = "";
        dialogueBox.SetActive(false);
        this.dialogueSentences = null;
        index = 0;

        playerRB.constraints = RigidbodyConstraints2D.None;
        playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (playerController != null)
        {
            playerController.enabled = true;
        }
    }
}

public void SkipDialogue()
{
    StopAllCoroutines();

    continueButton.SetActive(false);
    textDisplay.text = "";
    dialogueBox.SetActive(false);

    this.dialogueSentences = null;
    index = 0;

    playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;

    if (playerController != null)
    {
        playerController.enabled = true;
    }
}
}