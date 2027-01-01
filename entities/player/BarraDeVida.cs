using Godot;

public partial class BarraDeVida : TextureProgressBar
{
	[Export] public int HitsMaximos = 3;
	private int _vidaAtual;

	public override void _Ready()
	{
		MinValue = 0;
		MaxValue = HitsMaximos;
		Step = 1;

		_vidaAtual = HitsMaximos;
		Value = _vidaAtual;
	}

	public void TomarHit(int dano = 1)
	{
		if (_vidaAtual <= 0)
			return;

		_vidaAtual = Mathf.Clamp(_vidaAtual - dano, 0, HitsMaximos);
		Value = _vidaAtual;

		if (_vidaAtual == 0)
		{
			Morrer();
		}
	}

	public void Curar(int quantidade = 1)
	{
		_vidaAtual = Mathf.Clamp(_vidaAtual + quantidade, 0, HitsMaximos);
		Value = _vidaAtual;
	}

	private void Morrer()
	{
		GD.Print("Vida zerada!");
	}
}
