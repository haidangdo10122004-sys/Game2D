using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UpgradeUI : MonoBehaviour
{
    public GameObject panel;
    public Button[] buttons;

    public void Show(List<UpgradeData> upgrades, Player player)
    {
        panel.SetActive(true);
        Time.timeScale = 0f;

        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;

            TMP_Text text = buttons[i].GetComponentInChildren<TMP_Text>();

            text.text = upgrades[i].upgradeName;

            buttons[i].onClick.RemoveAllListeners();

            buttons[i].onClick.AddListener(() =>
            {
                upgrades[index].Apply(player);
                Hide();
            });
        }
    }

    public void Hide()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}