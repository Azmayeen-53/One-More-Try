using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    public void LoadNextlevel()
    {
       int nextSceneIndex= SceneManager.GetActiveScene().buildIndex +1;

       if(nextSceneIndex< SceneManager.sceneCountInBuildSettings)
        {
            Time.timeScale=1f;
            SceneManager.LoadScene(nextSceneIndex);
        }
    }
}
