using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData" , menuName = "Game/PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("Start")]
    public float maxHp;
    public float moveSpeed;

}
