using UnityEngine;

public class Usb : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Chỉ trigger khi Player chạm
        if (collision.CompareTag("Player"))
        {
            // Gọi GameManager để win game
            if (GameManager.Instance != null)
            {
                GameManager.Instance.WinGame();
            }
            else
            {
                Debug.LogWarning("GameManager.Instance chưa sẵn sàng!");
            }

            // Huỷ USB khỏi scene
            Destroy(gameObject);
        }
    }
}