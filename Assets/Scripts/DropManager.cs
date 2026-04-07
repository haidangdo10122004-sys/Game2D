using UnityEngine;

public class DropManager : MonoBehaviour
{
    public void HandleEnemyDead(Enemy enemy)
    {
        if (enemy.data == null) return;

        foreach (var drop in enemy.data.drops)
        {
            if (Random.value <= drop.dropRate)
            {
                GameObject obj = Instantiate(
                    drop.prefab,
                    enemy.transform.position,
                    Quaternion.identity
                );

                // nếu là EXP thì set value
                ExpItem exp = obj.GetComponent<ExpItem>();
                if (exp != null)
                {
                    exp.expValue = drop.amount;
                }
            }
        }
    }
}