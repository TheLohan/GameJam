using Godot;

public partial class Enemy : CharacterBody2D, IDamageable
{
    [Export] public int Health { get; set; } = 30;

    public void TakeDamage(int amount)
    {
        Health -= amount;
        GD.Print($"{Name} levou {amount} de dano. Vida: {Health}");

        if (Health <= 0)
            QueueFree();
    }
}