using System;
using UnityEngine;

public static class Elixirs
{
    public static int Banked { get; private set; }
    public static int Carried { get; private set; }
    public static int Total => Banked + Carried;

    public static event Action Changed;

    public static void StartRun()
    {
        Carried = Banked;
        Banked = 0;
        Changed?.Invoke();
    }

    public static void AddCarried(int amount)
    {
        if (amount <= 0)
            return;

        Carried += amount;
        Changed?.Invoke();
    }

    public static bool TryUseCarried()
    {
        if (Carried <= 0)
            return false;

        Carried--;
        Changed?.Invoke();
        return true;
    }

    public static int LoseCarried()
    {
        int lost = Carried;
        Carried = 0;
        Changed?.Invoke();
        return lost;
    }

    public static void BankCarried()
    {
        Banked += Carried;
        Carried = 0;
        Changed?.Invoke();
    }

    public static void Restore(int banked)
    {
        Banked = Mathf.Max(0, banked);
        Carried = 0;
        Changed?.Invoke();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetElixirs()
    {
        Banked = 0;
        Carried = 0;
        Changed = null;
    }
}
