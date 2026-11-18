using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoinToss : MonoBehaviour
{
    [SerializeField] private CasinoData casino;
    [SerializeField] private int betStep = 10;
    [SerializeField] private float flipTime = 0.8f;
    [SerializeField] private float flipFrameTime = 0.08f;

    [Header("UI")]
    [SerializeField] private GameObject closedMessage;
    [SerializeField] private GameObject game;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button minusButton;
    [SerializeField] private Button plusButton;
    [SerializeField] private Button maxButton;
    [SerializeField] private Button headsButton;
    [SerializeField] private Button tailsButton;

    private int bet;
    private Coroutine flip;

    private int Tier => VillageProgress.GetTier(BuildingType.Casino);
    private int MaxBet => Mathf.Min(Wallet.Gold, casino.GetMaxBet(Tier));
    private int MinBet => Mathf.Min(betStep, MaxBet);

    private void OnEnable()
    {
        Wallet.Changed += Refresh;
        VillageProgress.Changed += OnProgressChanged;
        minusButton.onClick.AddListener(DecreaseBet);
        plusButton.onClick.AddListener(IncreaseBet);
        maxButton.onClick.AddListener(SetMaxBet);
        headsButton.onClick.AddListener(PickHeads);
        tailsButton.onClick.AddListener(PickTails);

        coinText.text = "?";
        resultText.text = "";
        Refresh();
    }

    private void OnDisable()
    {
        Wallet.Changed -= Refresh;
        VillageProgress.Changed -= OnProgressChanged;
        minusButton.onClick.RemoveListener(DecreaseBet);
        plusButton.onClick.RemoveListener(IncreaseBet);
        maxButton.onClick.RemoveListener(SetMaxBet);
        headsButton.onClick.RemoveListener(PickHeads);
        tailsButton.onClick.RemoveListener(PickTails);
        flip = null;
    }

    private void OnProgressChanged(BuildingType changed)
    {
        if (changed == BuildingType.Casino)
            Refresh();
    }

    private void DecreaseBet() => SetBet(bet - betStep);
    private void IncreaseBet() => SetBet(bet + betStep);
    private void SetMaxBet() => SetBet(MaxBet);
    private void PickHeads() => Flip(CoinSide.Heads);
    private void PickTails() => Flip(CoinSide.Tails);

    private void SetBet(int value)
    {
        bet = value;
        Refresh();
    }

    private void Flip(CoinSide pick)
    {
        int staked = bet;
        if (flip != null || !Wallet.TrySpend(staked))
            return;

        CoinSide result = Random.value < 0.5f ? CoinSide.Heads : CoinSide.Tails;
        bool won = result == pick;
        if (won)
            Wallet.Add(staked * 2);

        flip = StartCoroutine(Animate(result, won, staked));
        Refresh();
    }

    private IEnumerator Animate(CoinSide result, bool won, int staked)
    {
        resultText.text = "";
        CoinSide shown = CoinSide.Heads;
        for (float elapsed = 0f; elapsed < flipTime; elapsed += flipFrameTime)
        {
            coinText.text = shown.ToString();
            shown = shown == CoinSide.Heads ? CoinSide.Tails : CoinSide.Heads;
            yield return new WaitForSeconds(flipFrameTime);
        }

        coinText.text = result.ToString();
        resultText.text = won ? $"{result}! You won {staked}" : $"{result}. You lost {staked}";
        flip = null;
        Refresh();
    }

    private void Refresh()
    {
        bool open = Tier > 0;
        closedMessage.SetActive(!open);
        game.SetActive(open);
        if (!open)
            return;

        bet = Mathf.Clamp(bet, MinBet, MaxBet);
        balanceText.text = $"Balance {Wallet.Gold}   Max bet {casino.GetMaxBet(Tier)}";
        betText.text = $"Bet {bet}";

        bool idle = flip == null;
        headsButton.interactable = idle && bet > 0;
        tailsButton.interactable = idle && bet > 0;
        minusButton.interactable = idle && bet > MinBet;
        plusButton.interactable = idle && bet < MaxBet;
        maxButton.interactable = idle && bet < MaxBet;
    }
}
