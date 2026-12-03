
using System;
using UnityEngine;

public class Fighter : MonoBehaviour
{
    [Header("Fighter Information")]
    [SerializeField] private string fighterName = "Player";

    [Header("Maximum Stats")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int maxEnergy = 50;
    [SerializeField] private int maxMomentum = 3;

    public string FighterName => fighterName;
    public int MaxHealth => maxHealth;
    public int MaxEnergy => maxEnergy;
    public int MaxMomentum => maxMomentum;

    public int Health { get; private set; }
    public int Energy { get; private set; }
    public int Momentum { get; private set; }
    public bool IsGuarding { get; private set; }

    public bool IsDefeated => Health <= 0;

    public event Action StatsChanged;

    public void ResetStats()
    {
        Health = maxHealth;
        Energy = maxEnergy;
        Momentum = 0;
        IsGuarding = false;

        StatsChanged?.Invoke();
    }

    public int TakeDamage(int amount)
    {
        if (IsGuarding)
        {
            amount = Mathf.RoundToInt(amount * 0.4f);
            IsGuarding = false;
        }

        int actualDamage = Mathf.Min(Health, amount);

        Health = Mathf.Max(0, Health - amount);

        StatsChanged?.Invoke();

        return actualDamage;
    }

    public void Heal(int amount)
    {
        Health = Mathf.Min(maxHealth, Health + amount);
        StatsChanged?.Invoke();
    }

    public bool SpendEnergy(int amount)
    {
        if (Energy < amount)
            return false;

        Energy -= amount;
        StatsChanged?.Invoke();

        return true;
    }

    public void RestoreEnergy(int amount)
    {
        Energy = Mathf.Min(maxEnergy, Energy + amount);
        StatsChanged?.Invoke();
    }

    public void DrainEnergy(int amount)
    {
        Energy = Mathf.Max(0, Energy - amount);
        StatsChanged?.Invoke();
    }

    public void AddMomentum(int amount)
    {
        Momentum = Mathf.Min(maxMomentum, Momentum + amount);
        StatsChanged?.Invoke();
    }

    public void ClearMomentum()
    {
        Momentum = 0;
        StatsChanged?.Invoke();
    }

    public void Guard()
    {
        IsGuarding = true;
        StatsChanged?.Invoke();
    }
}