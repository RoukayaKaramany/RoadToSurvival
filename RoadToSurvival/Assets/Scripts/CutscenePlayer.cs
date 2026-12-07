using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class CutscenePlayer : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public int nextLevel;

    void Start()
    {
        videoPlayer.loopPointReached += EndCutscene;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(nextLevel);
        }
    }

    void EndCutscene(VideoPlayer vp)
    {
        SceneManager.LoadScene(nextLevel);
    }
}
