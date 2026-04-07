using UnityEngine;

[CreateAssetMenu(fileName ="UpgradeData", menuName ="Game/UpgradeData")]
public abstract class UpgradeData : ScriptableObject
{
    public string upgradeName;
    
    public abstract void Apply(Player player);
}
