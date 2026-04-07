using UnityEngine;

[CreateAssetMenu(fileName ="HealthUpGradeData", menuName ="Game/UpgradeData/HealthUpgradeData")]
public class HealthUpgrade : UpgradeData
{
    public float amount;

    public override void Apply(Player player)
    {
        player.Heal(amount);
    }
}
