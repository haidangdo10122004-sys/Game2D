using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    public UpgradeUI upgradeUI;

    [Header("All Upgrades")]
    public List<UpgradeData> allUpgrades; // 👈 kéo từ Inspector

    private List<UpgradeData> currentChoices;

    private Player player;

    private void Awake()
    {
        Instance = this;
    }

    public void ShowUpgrade(Player playerRef)
    {
        player = playerRef;

        GenerateChoices();

        upgradeUI.Show(currentChoices, player);
    }

    void GenerateChoices()
    {
        currentChoices = new List<UpgradeData>();

        List<UpgradeData> temp = new List<UpgradeData>(allUpgrades);

        for (int i = 0; i < 3; i++)
        {
            int index = Random.Range(0, temp.Count);
            currentChoices.Add(temp[index]);
            temp.RemoveAt(index);
        }
    }
}