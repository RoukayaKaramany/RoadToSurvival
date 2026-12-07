using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class NavigationController : MonoBehaviour
{
    private static int retrySceneIndex = 1;

    public static void SetRetryScene(int sceneBuildIndex)
    {
        retrySceneIndex = sceneBuildIndex;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void onClickRetry(){
        SceneManager.LoadScene(retrySceneIndex);
    }

    public void onClickQuit(){
        Application.Quit();
    }
}
