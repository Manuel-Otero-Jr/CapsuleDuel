
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum BattleState
{
    Starting,
    Player1Turn,
    Player2Turn,
    ResolvingMove,
    GameOver
}

public class BattleManager : MonoBehaviour
{
    [Header("Fighters")]
    [SerializeField] private Fighter player1;
    [SerializeField] private Fighter player2;

    [Header("Effects")]
    [SerializeField] private BattleEffects effects;

    [Header("Battle Settings")]
    [SerializeField] private int energyPerTurn = 5;
    [SerializeField] private float turnDelay = 0.5f;
    [SerializeField] private int maximumRounds = 25;

    private readonly List<BattleMove> moves =
        new List<BattleMove>();

    public IReadOnlyList<BattleMove> Moves => moves;

    public Fighter Player1 => player1;
    public Fighter Player2 => player2;

    public Fighter CurrentFighter { get; private set; }
    public Fighter Opponent { get; private set; }

    public BattleState State { get; private set; }

    public int Round { get; private set; } = 1;

    public string BattleMessage { get; private set; }

    public event Action BattleChanged;

    public bool IsPlayerTurn =>
        State == BattleState.Player1Turn ||
        State == BattleState.Player2Turn;

    private void Start()
    {
        if (player1 == null || player2 == null)
        {
            Debug.LogError(
                "Assign both fighters in BattleManager.");

            enabled = false;
            return;
        }

        InitializeMoves();
        StartBattle();
    }

    private void InitializeMoves()
    {
        moves.Clear();

        moves.Add(new DamageMove("Strike", 0, 10));
        moves.Add(new DamageMove("Power Slash", 20, 25));
        moves.Add(new GuardMove());
        moves.Add(new RecoverMove());
        moves.Add(new HealMove());
        moves.Add(new EnergyBreakMove());
        moves.Add(new UltimateMove());
    }

    private void StartBattle()
    {
        State = BattleState.Starting;

        player1.ResetStats();
        player2.ResetStats();

        Round = 1;

        CurrentFighter = player1;
        Opponent = player2;

        State = BattleState.Player1Turn;

        SetMessage(
            "The duel begins! Player 1 goes first.");
    }

    public bool CanSelectMove(int index)
    {
        if (!IsPlayerTurn || CurrentFighter == null)
            return false;

        if (index < 0 || index >= moves.Count)
            return false;

        return moves[index].CanUse(CurrentFighter);
    }

    public void SelectMove(int index)
    {
        if (!CanSelectMove(index))
            return;

        State = BattleState.ResolvingMove;

        StartCoroutine(ResolveMove(moves[index]));
    }

    private IEnumerator ResolveMove(BattleMove move)
    {
        Fighter attacker = CurrentFighter;
        Fighter defender = Opponent;

        attacker.SpendEnergy(move.EnergyCost);

        SetMessage(
            $"{attacker.FighterName} selected "
            + $"{move.MoveName}...");

        if (effects != null && move.IsAttack)
        {
            if (move is UltimateMove)
            {
                effects.PlayUltimate();
            }

            yield return effects.PlayAttack(
                attacker,
                defender);
        }

        string result = move.Execute(
            attacker,
            defender);

        SetMessage(result);

        if (effects != null)
        {
            if (move.IsAttack)
                yield return effects.PlayHit(defender);
            else
                yield return effects.PlaySupport(attacker);
        }

        if (defender.IsDefeated)
        {
            if (effects != null)
                effects.PlayDefeat(defender);

            EndBattle(attacker);
            yield break;
        }

        yield return new WaitForSeconds(turnDelay);

        if (attacker == player2)
        {
            if (Round >= maximumRounds)
            {
                ResolveRoundLimit();
                yield break;
            }

            Round++;
        }

        SwitchTurn();
    }

    private void SwitchTurn()
    {
        Fighter previousFighter = CurrentFighter;

        CurrentFighter = Opponent;
        Opponent = previousFighter;

        CurrentFighter.RestoreEnergy(energyPerTurn);

        State = CurrentFighter == player1
            ? BattleState.Player1Turn
            : BattleState.Player2Turn;

        BattleChanged?.Invoke();
    }

    private void ResolveRoundLimit()
    {
        if (player1.Health > player2.Health)
            EndBattle(player1);
        else if (player2.Health > player1.Health)
            EndBattle(player2);
        else
            EndBattle(null);
    }

    private void EndBattle(Fighter winner)
    {
        State = BattleState.GameOver;

        if (effects != null)
        {
            effects.PlayVictory();
        }

        if (winner == null)
        {
            SetMessage("The duel ends in a draw!");
        }
        else
        {
            SetMessage(
                $"{winner.FighterName} wins the duel!");
        }
    }

    private void SetMessage(string message)
    {
        BattleMessage = message;

        Debug.Log(message);

        BattleChanged?.Invoke();
    }

    public void RestartBattle()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}