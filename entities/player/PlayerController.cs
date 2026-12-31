using Godot;
using System.Collections.Generic;

public partial class PlayerController : CharacterBody2D
{

	[Export] public float MoveSpeed { get; set; }= 180.0f;

    [ExportGroup("Sword")]
    [Export] public int SwordDamage { get; set; } = 10;
    [Export] public float AttackDuration { get; set; } = 0.15f; 
    [Export] public float AttackCooldown { get; set; } = 0.35f; 

	private Node2D _aimPivot;
	private Area2D _swordHitbox;
	private Vector2 _aimDirection = Vector2.Right;

	private float _attackTimer = 0.0f;
	private float _cooldownTimer = 0.0f;
	private readonly HashSet<Node2D> _hitTargets = new();

	private bool IsAttacking => _attackTimer > 0.0f;

    public override void _Ready()
	{
		_aimPivot = GetNode<Node2D>("AimPivot");
		_swordHitbox = GetNode<Area2D>("AimPivot/SwordHitbox");

		_swordHitbox.Monitoring = false;
		_swordHitbox.BodyEntered += OnSwordHit;
    }

	public override void _PhysicsProcess(double delta)
	{
		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = direction * MoveSpeed;
		MoveAndSlide();

		UpdateAttack((float)delta);

		if(!IsAttacking)
            UpdateAim();

        if (Input.IsActionJustPressed("quick_attack") && _cooldownTimer <= 0.0f)
			Attack();
	}

	private void UpdateAim()
	{
		Vector2 aim = GetGlobalMousePosition() - GlobalPosition;

		if (!aim.IsZeroApprox())
			_aimDirection = aim.Normalized();

		_aimPivot.Rotation = _aimDirection.Angle();
    }

	private void Attack()
	{
		_attackTimer = AttackDuration;
		_cooldownTimer = AttackCooldown;
		_hitTargets.Clear();
		_swordHitbox.Monitoring = true;
    }

    private void UpdateAttack(float delta)
    {
        _cooldownTimer -= delta;

        if (!IsAttacking) return;

        _attackTimer -= delta;
        if (!IsAttacking)
            _swordHitbox.Monitoring = false;
    }

    private void OnSwordHit(Node2D body)
    {
        if (body is IDamageable target && _hitTargets.Add(body))
            target.TakeDamage(SwordDamage);
    }
}
