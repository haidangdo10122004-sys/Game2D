using UnityEngine;

public class GameWinpanel : MonoBehaviour
{
    public GameObject gameWinPanel;

    public void ShowGameWin()
    {
        if (gameWinPanel != null)
        {
            gameWinPanel.SetActive(true);
            Time.timeScale = 0f; // pause game
        }
    }

    public void Exit()
    {
        // Không load scene nữa, dùng UI panel
        Time.timeScale = 1f;
        GameManager.Instance.BackToMenu();
    }
}