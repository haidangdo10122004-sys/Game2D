using UnityEngine;

public class MainMenuButtons : MonoBehaviour
{
    public void PlayButton()
    {
        GameManager.Instance.StartGame();
    }

    public void ExitButton()
    {
        GameManager.Instance.QuitGame();
    }
}