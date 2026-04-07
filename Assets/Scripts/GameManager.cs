using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject gameplayPanel;  // panel chứa gameplay UI
    public GameOverUI gameOverUI;
    public GameWinpanel winPanel;
    public WaveUI waveUI;

    [Header("Player")]
    public Player player;  // gán Player trong Inspector

    private void Awake()
    {
        // Singleton
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Khi bắt đầu, hiện MainMenu, ẩn gameplay
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        
        // Subscribe Player dead event
        if (player != null)
        {
            player.OnPlayerDead += HandlePlayerDead;
            player.gameObject.SetActive(false); // ẩn player lúc menu
        }
    }

    // ================= Main Menu =================
    public void StartGame()
    {
        mainMenuPanel.SetActive(false);
        gameplayPanel.SetActive(true);

        player.gameObject.SetActive(true);
        player.currentHp = player.dataPlayer.maxHp;

        // Gán target cho tất cả enemy
        Enemy[] enemies = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy e in enemies)
        {
            e.gameObject.SetActive(true); // bật enemy nếu đang disable
            e.SetTarget(player.transform); // gán target
        }

        Time.timeScale = 1f;

        // 👉 HIỆN WAVE 1 NGAY KHI BẤM PLAY
        if (waveUI != null)
        {
            waveUI.ShowWave(1);
        }

        // 👉 Bắt đầu spawn wave sau 1 chút
        FindFirstObjectByType<WaveEnemy>().StartSpawnAfterDelay();
    }

    public void BackToMenu()
    {
        // Ẩn gameplay, show MainMenu
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);

        // Ẩn player
        if (player != null) player.gameObject.SetActive(false);

        // Reset time
        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        Debug.Log("Thoát game");
        Application.Quit();
    }

    // ================= Player dead =================
    private void HandlePlayerDead()
    {
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        yield return new WaitForSeconds(1f);
        if (gameOverUI != null) gameOverUI.ShowGameOver();

        // Ẩn gameplay và player
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (player != null) player.gameObject.SetActive(false);
    }

    // ================= Win game =================
    public void WinGame()
    {
        StartCoroutine(GameWinSequence());
    }

    private IEnumerator GameWinSequence()
    {
        yield return new WaitForSeconds(0.5f);
        if (winPanel != null) winPanel.ShowGameWin();

        // Ẩn gameplay và player
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (player != null) player.gameObject.SetActive(false);
    }

}