using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
public class BulletPool : MonoBehaviour
{
    public GameObject bulletPrefabs;
    public int poolSize = 20;

    private List<GameObject> pool;
    
    void Start()
    {
        pool = new List<GameObject>();

        for(int i=0; i <= poolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefabs);
            bullet.SetActive(false);
            pool.Add(bullet);

        }
    }

    public GameObject GetBullet()
    {
        foreach(GameObject bullet in pool)
        {
            if (!bullet.activeInHierarchy)
            {
                bullet.SetActive(true);
                return bullet;
            }
        }
        // Nếu hết → tạo thêm (optional)
        GameObject newBullet = Instantiate(bulletPrefabs);
        pool.Add(newBullet);
        return newBullet;
    }
}
