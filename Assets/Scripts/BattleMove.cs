
using UnityEngine;

public abstract class BattleMove
{
    public string MoveName { get; }
    public string Description { get; }
    public int EnergyCost { get; }

    public virtual bool IsAttack => false;

    protected BattleMove(
        string name,
        string description,
        int cost)
    {
        MoveName = name;
        Description = description;
        EnergyCost = cost;
    }

    public virtual bool CanUse(Fighter user)
    {
        return user.Energy >= EnergyCost;
    }

    public abstract string Execute(
        Fighter user,
        Fighter target);
}

public class DamageMove : BattleMove
{
    private readonly int damage;

    public override bool IsAttack => true;

    public DamageMove(string name, int cost, int damage)
        : base(name, $"Deal {damage} damage.", cost)
    {
        this.damage = damage;
    }

    public override string Execute(
        Fighter user,
        Fighter target)
    {
        int dealt = target.TakeDamage(damage);

        user.AddMomentum(1);

        return $"{user.FighterName} used {MoveName}!"
             + $" {dealt} damage dealt.";
    }
}

public class GuardMove : BattleMove
{
    public GuardMove()
        : base("Guard", "Reduce the next hit by 60%.", 0)
    {
    }

    public override bool CanUse(Fighter user)
    {
        return base.CanUse(user) && !user.IsGuarding;
    }

    public override string Execute(
        Fighter user,
        Fighter target)
    {
        user.Guard();

        return $"{user.FighterName} is guarding!";
    }
}

public class RecoverMove : BattleMove
{
    public RecoverMove()
        : base("Recover", "Restore 20 energy.", 0)
    {
    }

    public override bool CanUse(Fighter user)
    {
        return user.Energy < user.MaxEnergy;
    }

    public override string Execute(
        Fighter user,
        Fighter target)
    {
        int previousEnergy = user.Energy;

        user.RestoreEnergy(20);

        return $"{user.FighterName} recovered "
             + $"{user.Energy - previousEnergy} energy!";
    }
}

public class HealMove : BattleMove
{
    public HealMove()
        : base("Heal", "Restore 15 health.", 25)
    {
    }

    public override bool CanUse(Fighter user)
    {
        return base.CanUse(user)
            && user.Health < user.MaxHealth;
    }

    public override string Execute(
        Fighter user,
        Fighter target)
    {
        int previousHealth = user.Health;

        user.Heal(15);

        return $"{user.FighterName} restored "
             + $"{user.Health - previousHealth} HP!";
    }
}

public class EnergyBreakMove : BattleMove
{
    public override bool IsAttack => true;

    public EnergyBreakMove()
        : base(
            "Energy Break",
            "Deal 8 damage and drain 15 enemy energy.",
            10)
    {
    }

    public override string Execute(
        Fighter user,
        Fighter target)
    {
        int dealt = target.TakeDamage(8);

        int previousEnergy = target.Energy;

        target.DrainEnergy(15);
        user.AddMomentum(1);

        return $"{user.FighterName} dealt {dealt} damage "
             + $"and drained "
             + $"{previousEnergy - target.Energy} energy!";
    }
}

public class UltimateMove : BattleMove
{
    public override bool IsAttack => true;

    public UltimateMove()
        : base(
            "Rift Burst",
            "Deal 35 damage. Requires full momentum.",
            0)
    {
    }

    public override bool CanUse(Fighter user)
    {
        return user.Momentum >= user.MaxMomentum;
    }

    public override string Execute(
        Fighter user,
        Fighter target)
    {
        int dealt = target.TakeDamage(35);

        user.ClearMomentum();

        return $"{user.FighterName} unleashed RIFT BURST!"
             + $" {dealt} damage dealt!";
    }
}