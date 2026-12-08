using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    public int nextLevel;
    public AudioSource audioSource;
    public AudioClip winningSound;
        void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" )
        {
            audioSource.PlayOneShot(winningSound);
            SceneManager.LoadScene(nextLevel);
        }}
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
