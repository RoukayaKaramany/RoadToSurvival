using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlayGame (){
        SceneManager.LoadScene(1);
    }

    public void EnterOptions (){
        SceneManager.LoadScene(12);
    }

    public void ClickQuit(){
        Application.Quit();
    }
    public void ClickBack (){
        SceneManager.LoadScene(0);
    }
}
