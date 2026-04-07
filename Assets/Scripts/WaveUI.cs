using UnityEngine;
using TMPro;

public class WaveUI : MonoBehaviour
{
    public GameObject panel; // panel chứa TMP_Text
    public TMP_Text waveText;

    public float displayTime = 1.5f; // hiển thị bao lâu

    public void ShowWave(int waveNumber)
    {
        if (panel == null || waveText == null) return;
        // 🔥 HỦY tất cả Invoke cũ (QUAN TRỌNG)
        CancelInvoke();

        waveText.text = "Wave " + waveNumber;
        panel.SetActive(true);

        // Ẩn sau displayTime
        Invoke(nameof(Hide), displayTime);
    }

    void Hide()
    {
        panel.SetActive(false);
    }
}