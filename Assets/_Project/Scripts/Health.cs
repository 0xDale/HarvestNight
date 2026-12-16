using System;
using UnityEngine;

// Здоровье. Один скрипт и для игрока, и для врагов.
public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invincibleTime = 0.5f; // после удара немного не получаем урон
    [SerializeField] private AudioClip hurtSound;          // звук получения урона (можно пусто)

    public int Current { get; private set; }
    public int Max => maxHealth;
    public bool IsFull => Current >= maxHealth;

    public event Action OnChanged; // для полоски/сердечек в UI
    public event Action OnDied;    // для game over или смерти врага

    private float lastHitTime = -100f;

    private void Awake()
    {
        Current = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (Current <= 0) { return; }                              // уже мёртв
        if (Time.time < lastHitTime + invincibleTime) { return; }  // ещё мигаем после удара

        lastHitTime = Time.time;
        Current -= damage;
        if (Current < 0) { Current = 0; }
        OnChanged?.Invoke();
        if (hurtSound != null) { AudioSource.PlayClipAtPoint(hurtSound, Camera.main.transform.position); }

        if (Current == 0) { OnDied?.Invoke(); }
    }

    // Задать здоровье при создании (сильные призраки поздними ночами).
    public void SetMax(int value)
    {
        maxHealth = value;
        Current = value;
        OnChanged?.Invoke();
    }

    // Улучшение: ещё одно сердечко (сразу полное).
    public void IncreaseMax(int amount)
    {
        maxHealth += amount;
        Current += amount;
        OnChanged?.Invoke();
    }

    public void Heal(int amount)
    {
        Current = Mathf.Min(Current + amount, maxHealth);
        OnChanged?.Invoke();
    }
}
