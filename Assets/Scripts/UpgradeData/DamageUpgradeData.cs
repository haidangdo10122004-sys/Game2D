using UnityEngine;

[CreateAssetMenu(fileName = "DamageUpgradeData", menuName = "Game/UpgradeData/DamageUpgradeData")]
public class DamageUpgradeData : UpgradeData
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float amount;

    public override void Apply(Player player)
    {
        player.damage += amount;
    }
}
