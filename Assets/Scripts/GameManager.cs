using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    static bool skipMenu;

    [Header("References")]
    public Rigidbody2D bird;
    public ParticleSystem deathExplosion;
    public CameraShake cameraShake;

    [Header("UI")]
    public GameObject mainMenuPanel, hudPanel, pausePanel, gameOverPanel;
    public TMP_Text scoreText, finalScoreText, bestText, menuBestText;

    [Header("Audio")]
    public AudioSource musicSource, sfxSource;
    public AudioClip hitSound, scoreSound, clickSound;

    bool started, paused, over;
    int score;

    public bool IsPlaying => started && !paused && !over;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        if (bird) bird.simulated = false;
        SetText(menuBestText, "Best: " + PlayerPrefs.GetInt("Best", 0));
        ShowOnly(mainMenuPanel);

        // No menu built yet? Start straight away so you can test.
        if (skipMenu || mainMenuPanel == null) { skipMenu = false; StartGame(); }
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame && started && !over)
            TogglePause();

        // Quick restart with R while testing
        if (over && Keyboard.current.rKey.wasPressedThisFrame) Restart();
    }

    public void StartGame()
    {
        started = true;
        if (bird) bird.simulated = true;
        score = 0;
        SetText(scoreText, "0");
        ShowOnly(hudPanel);
    }

    public void AddScore()
    {
        if (over) return;
        score++;
        SetText(scoreText, score.ToString());
        PlaySound(scoreSound);
    }

    public void GameOver()
    {
        if (over) return;
        over = true;
        Debug.Log("Game Over! Score: " + score);

        if (deathExplosion && bird)
        {
            deathExplosion.transform.position = bird.position;
            deathExplosion.Play();
        }
        if (bird) bird.gameObject.SetActive(false);
        if (cameraShake) cameraShake.Shake(0.4f, 0.35f);
        PlaySound(hitSound);
        if (musicSource) musicSource.pitch = 0.8f;

        int best = PlayerPrefs.GetInt("Best", 0);
        if (score > best) { best = score; PlayerPrefs.SetInt("Best", best); }
        SetText(finalScoreText, "Score: " + score);
        SetText(bestText, "Best: " + best);

        Invoke(nameof(ShowGameOver), 0.8f);
    }

    void ShowGameOver() { ShowOnly(gameOverPanel); }

    public void TogglePause()
    {
        paused = !paused;
        Time.timeScale = paused ? 0f : 1f;
        if (pausePanel) pausePanel.SetActive(paused);
        if (musicSource) musicSource.volume = paused ? 0.15f : 0.5f;
    }

    public void Restart() { skipMenu = true; ReloadScene(); }
    public void MainMenu() { skipMenu = false; ReloadScene(); }

    void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void PlayClick() { PlaySound(clickSound); }

    // ---- helpers that skip anything not assigned yet ----
    void PlaySound(AudioClip clip)
    {
        if (sfxSource && clip) sfxSource.PlayOneShot(clip);
    }

    void SetText(TMP_Text t, string value)
    {
        if (t) t.text = value;
    }

    void ShowOnly(GameObject panel)
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (hudPanel) hudPanel.SetActive(false);
        if (pausePanel) pausePanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (panel) panel.SetActive(true);
    }
}