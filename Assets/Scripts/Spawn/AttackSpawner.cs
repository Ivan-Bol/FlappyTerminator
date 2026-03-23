public class AttackSpawner : Spawner<Attack>
{
    protected override void ActionOnGet(Attack attack)
    {
        base.ActionOnGet(attack);
        attack.AttackReleased += ReleaseItem;
    }

    protected override void ActionOnRelease(Attack attack)
    {
        base.ActionOnRelease(attack);
        attack.AttackReleased -= ReleaseItem;
    }
}