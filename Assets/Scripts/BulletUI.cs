using TMPro;
using UnityEngine;

public class BulletUI : MonoBehaviour
{
    public TMP_Text ammoText;

    public void UpdateAmmo(int current, int max)
    {
        ammoText.text = current + " / " + max;
    }
}
