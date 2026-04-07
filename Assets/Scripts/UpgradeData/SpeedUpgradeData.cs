using UnityEngine;

[CreateAssetMenu(fileName = "SpeedUpgradeData", menuName = "Game/UpgradeData/SpeedUpgradeData")]
public class SpeedUpgradeData : UpgradeData
{
    public float amount;

    public override void Apply(Player player)
    {
        player.dataPlayer.moveSpeed += amount;
    }
}
