using System;
using UnityEngine;

public static class Wallet
{
    public const int StartingGold = 0;

    public static int Gold { get; private set; } = StartingGold;
    public static int RunGold { get; private set; }

    public static event Action Changed;

    public static void Add(int amount)
    {
        if (amount <= 0)
            return;

        Gold += amount;
        Changed?.Invoke();
    }

    public static bool TrySpend(int amount)
    {
        if (amount <= 0 || amount > Gold)
            return false;

        Gold -= amount;
        Changed?.Invoke();
        return true;
    }

    public static void StartRun()
    {
        RunGold = 0;
        Changed?.Invoke();
    }

    public static void AddRunGold(int amount)
    {
        if (amount <= 0)
            return;

        RunGold += amount;
        Changed?.Invoke();
    }

    public static int LoseRunGold(int percent)
    {
        int lost = Mathf.RoundToInt(RunGold * Mathf.Clamp(percent, 0, 100) / 100f);
        RunGold -= lost;
        Changed?.Invoke();
        return lost;
    }

    public static void BankRunGold()
    {
        Gold += RunGold;
        RunGold = 0;
        Changed?.Invoke();
    }

    public static void Restore(int gold)
    {
        Gold = Mathf.Max(0, gold);
        RunGold = 0;
        Changed?.Invoke();
    }

    // Domain reload is disabled in this project, so statics survive between play sessions unless reset here.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetWallet()
    {
        Gold = StartingGold;
        RunGold = 0;
        Changed = null;
    }
}
