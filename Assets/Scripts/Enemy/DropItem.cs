using UnityEngine;

[System.Serializable]
public class DropItem
{
    public GameObject prefab;   // object rơi (exp, gold...)
    public int amount;          // giá trị (exp, tiền...)
    public float dropRate;      // tỉ lệ rơi (0 → 1)
}