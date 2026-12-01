using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class MusicButtonController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buttonText;
    private MusicManager musicManager;


    private void Start()
    {
        musicManager =FindFirstObjectByType<MusicManager>();
        UpdateButtonText();
    }

    public void ToggleMusic()
    {
        if(musicManager == null) return;

        musicManager.ToggleMusic();
        UpdateButtonText();
    }

      private void UpdateButtonText()
    {
        if (musicManager == null) return;

        buttonText.text = musicManager.IsMusicMuted() ? "♪" : "♫";
    }
}
