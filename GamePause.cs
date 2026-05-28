using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public PlayerMovement playerRef;

    bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && GameManajer.instance.isGameActive)
        {

            Debug.Log("esc kepencet");
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        pausePanel.SetActive(true);

        Time.timeScale = 0f; // pause semua
        playerRef.enabled = false; // matiin kontrol player

        isPaused = true;
    }

    public void Resume()
    {
        pausePanel.SetActive(false);

        Time.timeScale = 1f;
        playerRef.enabled = true;

        isPaused = false;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}