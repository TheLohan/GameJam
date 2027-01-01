using System.Numerics;
using System.Xml;
using Godot;

public partial class PlayerController : CharacterBody2D
{

	[Export] public float MoveSpeed { get; set; }= 180.0f;
	[Export] public PackedScene ProjectileScene { get; set; }

	[ExportGroup("Aim Assist")]
	[Export] public float AssistRange { get; set; } = 300.0f;
	[Export] public float AssistAngleDegrees { get; set; } = 25.0f;

	private Node2D _aimPivot;
	private Marker2D _muzzle;
	private Vector2 _aimDirection = Vector2.Right;

	private override void _Ready()
	{
		_aimPivot = GetNode<Node2D>("AimPivot");
		_muzzle = GetNode<Marker2D>("AimPivot/Muzzle");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = direction * MoveSpeed;
		MoveAndSlide();

		UpdateAim(move);

		if (Input.IsActionJustPressed("quick_attack"))
			Attack();
	}

	private void UpdateAim(Vector2 move)
	{
		Vector;
	}

}
