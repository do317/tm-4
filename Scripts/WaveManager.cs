using Godot;
using System;
using System.Collections.Generic;
using System.Threading;

public record WavePlan(int ChaserCount, int ShooterCount);

public partial class WaveManager : Node
{
    private readonly List<Enemy> activeEnemies = new();
    private readonly List<Enemy> defeatedBuffer = new();

	
    public static readonly BulletPool enemyBullets = new();

    private readonly Dictionary<string, int> stats = new()
    {
        ["wave"] = 0,
        ["score"] = 0,
        ["defeated"] = 0
    };

    private readonly List<WavePlan> waves = new()
    {
        new WavePlan(2, 4), 
        new WavePlan(3, 7), 
        new WavePlan(4, 9)  
    };

    private readonly Vector2[] spawnPoints = new Vector2[]
    {
        new(140, 120),
        new(980, 120),
        new(140, 520),
        new(980, 520),
        new(560, 100),
        new(560, 540)
    };

    private Player player;
    private Label statusLabel;
    private Label messageLabel;
    private bool gameEnded = false;

	
    [Export] public PackedScene BulletScene { get; set; } = GD.Load<PackedScene>("res://Scenes/Bullet.tscn");
    [Export] public int BulletPoolSize { get; set; } = 50;


    [Export]
    public Texture2D textureEnemy;
    [Export]
    public Texture2D textureEnemyShooter;

    public override void _Ready()
    {
		enemyBullets.Initialize(this, BulletScene, BulletPoolSize);
        player = GetParent().GetNodeOrNull<Player>("Player");
        statusLabel = GetParent().GetNodeOrNull<Label>("HUD/StatusLabel");
        messageLabel = GetParent().GetNodeOrNull<Label>("HUD/MessageLabel");

        CallDeferred(nameof(StartNextWave));
    }
	

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("restart"))
        {
            GetTree().ReloadCurrentScene();
			enemyBullets.Initialize(this, BulletScene, BulletPoolSize);

            return;
        }

        if (gameEnded) return;

        if (player != null && !player.IsAlive)
        {
            gameEnded = true;
            SetMessage("SPĒLE BEIGUSIES! Nospied R, lai mēģinātu vēlreiz.");
            UpdateHud();
            return;
        }

        RemoveDefeatedEnemies();

        if (activeEnemies.Count == 0)
        {
            StartNextWave();
        }

        UpdateHud();
    }

    private void RemoveDefeatedEnemies()
    {
        defeatedBuffer.Clear();

        foreach (Enemy enemy in activeEnemies)
        {
            if (!IsInstanceValid(enemy) || !enemy.IsAlive)
            {
                defeatedBuffer.Add(enemy);
            }
        }

        foreach (Enemy defeated in defeatedBuffer)
        {
            activeEnemies.Remove(defeated);
            if (IsInstanceValid(defeated))
            {
                stats["score"] += defeated.ScoreValue;
                stats["defeated"] += 1;
                defeated.QueueFree();
            }
        }
    }

	private Vector2 getSpawn(int idx)
	{
		Random rng = new Random();
		return spawnPoints[idx % spawnPoints.Length] + new Vector2((float)(rng.NextDouble()*100)-50,(float)(rng.NextDouble()*100)-50);
	}
	

    private void StartNextWave()
    {
        int nextWaveIndex = stats["wave"];
        if (nextWaveIndex >= waves.Count)
        {
            gameEnded = true;
            SetMessage($"UZVARA! Visi {waves.Count} viļņi pieveikti! Punkti: {stats["score"]} (R — sākt no jauna)");
            UpdateHud();
            return;
        }

        WavePlan plan = waves[nextWaveIndex];
        stats["wave"] = nextWaveIndex + 1;

        int spawnIndex = 0;
        for (int i = 0; i < plan.ChaserCount; i++)
        {
            SpawnEnemy(new Chaser(), getSpawn(spawnIndex));
            spawnIndex++;
        }

        for (int i = 0; i < plan.ShooterCount; i++)
        {
            SpawnEnemy(new Shooter(), getSpawn(spawnIndex));
            spawnIndex++;
        }

        SetMessage($"Vilnis {stats["wave"]}/{waves.Count} — Ienaidnieki: {activeEnemies.Count}");
        UpdateHud();
    }

    private void SpawnEnemy(Enemy enemy, Vector2 pos)
    {
		enemy.EnsureComponents(this);
        GetParent().AddChild(enemy);
        enemy.Setup(player, pos);
        activeEnemies.Add(enemy);
    }

    private void UpdateHud()
    {
        if (statusLabel == null) return;

        int hp = player != null ? player.Hp : 0;
        int maxHp = player != null ? player.MaxHp : 100;

        statusLabel.Text =
            $"Vilnis: {stats["wave"]}/{waves.Count} | " +
            $"Aktīvie ienaidnieki: {activeEnemies.Count} | " +
            $"Uzveikti: {stats["defeated"]} | " +
            $"Punkti: {stats["score"]} | " +
            $"HP: {hp}/{maxHp}";
    }

    private void SetMessage(string text)
    {
        if (messageLabel != null)
        {
            messageLabel.Text = text;
        }
        GD.Print($"[WaveManager] {text}");
    }
}