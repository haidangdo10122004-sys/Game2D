using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    public Image hpBar;
    public Image expBar;

    public void UpdateHP(float current, float max)
    {
        hpBar.fillAmount = current / max;
    }

    public void UpdateEXP(float current, float max)
    {
        expBar.fillAmount = current / max;
    }
}