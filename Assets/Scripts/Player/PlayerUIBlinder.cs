using UnityEngine;

public class PlayerUIBlinder : MonoBehaviour
{
    public Player player;
    public UIManager ui;

    void Start()
    {
        player.OnHpChanged += ui.UpdateHP;
        player.OnExpChanged += ui.UpdateEXP;
        // Update lần đầu
        ui.UpdateHP(player.currentHp, player.dataPlayer.maxHp);
        ui.UpdateEXP(player.currentExp, player.maxExp);
    }
    void OnDestroy()
    {
        player.OnHpChanged -= ui.UpdateHP;
        player.OnExpChanged -= ui.UpdateEXP;
    }
}
