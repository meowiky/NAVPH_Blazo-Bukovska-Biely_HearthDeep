using System;
using UnityEngine;

public static class Wallet
{
    public const int DummyStartingGold = 100;

    public static int Gold { get; private set; } = DummyStartingGold;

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

    // Domain reload is disabled in this project, so statics survive between play sessions unless reset here.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetWallet()
    {
        Gold = DummyStartingGold;
        Changed = null;
    }
}
