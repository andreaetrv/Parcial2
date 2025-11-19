using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public event Action<int, int> OnHealthChanged;
    [SerializeField] private int maxHP = 5;
    public int Current { get; private set; }

    void Start()
    {
        Current = maxHP;
        OnHealthChanged?.Invoke(Current, maxHP);
    }

    public void ApplyDamage(int dmg)
    {
        if (Current <= 0) return;
        Current = Mathf.Max(0, Current - dmg);
        OnHealthChanged?.Invoke(Current, maxHP);
        if (Current == 0)
        {
            SendMessage("OnDied", SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            SendMessage("OnDamaged", SendMessageOptions.DontRequireReceiver);
        }
    }

    public void ResetHealth()
    {
        Current = maxHP;
        OnHealthChanged?.Invoke(Current, maxHP);
    }
}
