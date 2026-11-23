using Godot;

public partial class Shooter : Enemy
{
    public Shooter()
    {
        EnemyName = "Shooter";
        Speed = 115.0f;
        Hp = 20;
        DetectRange = 480.0f;
        AttackRange = 240.0f;
        AttackDamage = 8;
        AttackInterval = 1.2f;
        ScoreValue = 150;
        BodyColor = new Color(0.68f, 0.32f, 0.92f); // Violets distances šāvējs
    }

    protected override void PerformAttack(double delta)
    {
        if (player == null || !player.IsAlive) return;

        LookAt(player.GlobalPosition);
        attackCooldown -= delta;

        if (attackCooldown <= 0.0)
        {
            attackCooldown = AttackInterval;
            //player.TakeDamage(AttackDamage);

            Bullet pooledBullet = WaveManager.enemyBullets.GetBullet();
            if (pooledBullet == null) return; // Krātuve pilnībā aizņemta

GD.Print(pooledBullet);
            pooledBullet.Damage = AttackDamage;
            pooledBullet.Fire(GlobalPosition, Transform.X, true,this);

            GD.Print($"[{EnemyName}] Izšāva no distances ({GlobalPosition.DistanceTo(player.GlobalPosition):F0} px)!");
        }
    }
}