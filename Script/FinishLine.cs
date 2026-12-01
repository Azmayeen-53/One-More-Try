using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private GameObject levelCompleteCanvas;
    [SerializeField] private int unlocksLevel =2;
  private bool levelCompleted = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (levelCompleted) return;

        PlayerDeath player = collision.GetComponent<PlayerDeath>();

        if (player != null)
        {
            levelCompleted = true;
            
            int currentUnlocked =PlayerPrefs.GetInt("UnlockedLevel", 1);

            if(unlocksLevel> currentUnlocked)
            {
                PlayerPrefs.SetInt("UnlockedLevel", unlocksLevel);
                PlayerPrefs.Save();
            }

           levelCompleteCanvas.SetActive(true);
        }
    }


}
