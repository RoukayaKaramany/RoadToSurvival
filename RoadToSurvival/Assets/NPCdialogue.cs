using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCdialogue : MonoBehaviour
{
    public  DialogueManager dialogueManager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other){
        if (other.tag=="Player"){
            if (other.tag=="Player"){
                string[] dialogue={"Dr.Evans:Atlas,Alice must be taken to the hospital she is injured in her arm",
                "she needs medication","I will guide you inside i know the directions",};
           
           dialogueManager.SetSentences(dialogue);
           dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
            
            Destroy(GetComponent<BoxCollider2D>(),5f);
            }
        }
    }
}
