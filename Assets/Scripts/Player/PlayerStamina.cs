using UnityEngine;
using System;

public class PlayerStamina : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private int maxStamina = 10;
    [SerializeField] private float regenRatePerSecond = 1f;

    public int Current { get; private set; }
    public bool IsDraining { get; set; }  // el enemigo la pone en true/false

    public event Action<int, int> OnStaminaChanged;

    void Start()
    {
        Current = maxStamina;
        OnStaminaChanged?.Invoke(Current, maxStamina);
    }

    void Update()
    {
        if (!IsDraining)
        {
            Regenerate();
        }
        // Importante: si está drenando, NO se regenera (la consigna lo pide)
    }

    void Regenerate()
    {
        if (Current >= maxStamina) return;

        float amountToAdd = regenRatePerSecond * Time.deltaTime;
        // acumulamos en un buffer para subir de a 1 por segundo
        _regenAccumulator += amountToAdd;
        if (_regenAccumulator >= 1f)
        {
            int intAmount = Mathf.FloorToInt(_regenAccumulator);
            _regenAccumulator -= intAmount;
            AddStamina(intAmount);
        }
    }

    float _regenAccumulator;

    public void Drain(int amount)
    {
        if (amount <= 0) return;
        Current = Mathf.Max(0, Current - amount);
        OnStaminaChanged?.Invoke(Current, maxStamina);
    }

    public void AddStamina(int amount)
    {
        if (amount <= 0) return;
        Current = Mathf.Min(maxStamina, Current + amount);
        OnStaminaChanged?.Invoke(Current, maxStamina);
    }
}

