using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;  // Soluk arka plan + 3 buton
    public GameObject player;      // Oyun bittiyse (player gizliyse) menü açılmasın
    public GameManager gm;

    bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Cancel();
            else if (player != null && player.activeSelf) Pause();
        }
    }

    void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;   // Oyunu dondur (fizik, hareket, düşman durur)
    }

    // CANCEL: kaldığın yerden devam et (sahne yeniden yüklenmez)
    public void Cancel()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // RESTART: bulunduğun level'ı, o level'a girdiğin skorla baştan başlat
    public void Restart()
    {
        gm.RestartLevel();
    }

    // QUIT: oyundan çık
    public void Quit()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
