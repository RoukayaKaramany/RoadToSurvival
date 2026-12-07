using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dialogue_Tutorial : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    private string[] dialogueSentences;
    private int index = 0;

    public float typingSpeed;
    public GameObject continueButton;
    public GameObject dialogueBox;

    void Start()
    {
        dialogueBox.SetActive(false);
        continueButton.SetActive(false);
    }

    public void SetSentences(string[] sentences)
    {
        this.dialogueSentences = sentences;
        index = 0;
    }

    public IEnumerator TypeDialogue()
    {
        dialogueBox.SetActive(true);
        continueButton.SetActive(false);
        textDisplay.text = "";

        foreach (char letter in dialogueSentences[index].ToCharArray())
        {
            textDisplay.text += letter;

            yield return new WaitForSeconds(typingSpeed);
        }

        continueButton.SetActive(true);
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
    }
}