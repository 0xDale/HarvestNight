using System;
using UnityEngine;

// Сумка игрока: считает, сколько чего собрано.
public class Inventory : MonoBehaviour
{
    public int Pumpkins { get; private set; }
    public int Souls { get; private set; }

    // Событие: "в сумке что-то поменялось". На него подпишется UI.
    public event Action OnChanged;

    public void AddPumpkin(int amount)
    {
        Pumpkins += amount;
        OnChanged?.Invoke();
    }

    // Потратить тыквы. Если не хватает — false и ничего не тратим.
    public bool UsePumpkins(int amount)
    {
        if (Pumpkins < amount) { return false; }
        Pumpkins -= amount;
        OnChanged?.Invoke();
        return true;
    }

    // Потратить души (они тоже валюта для улучшений).
    public bool UseSouls(int amount)
    {
        if (Souls < amount) { return false; }
        Souls -= amount;
        OnChanged?.Invoke();
        return true;
    }

    public void AddSoul(int amount)
    {
        Souls += amount;
        OnChanged?.Invoke();
    }
}
