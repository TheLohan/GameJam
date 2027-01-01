using Godot;

public partial class BarraDeMana : TextureProgressBar
{
	[Export] public float ManaMaxima = 100f;
	private float _manaAtual;

	public override void _Ready()
	{
		MinValue = 0;
		MaxValue = ManaMaxima;
		_manaAtual = ManaMaxima;
		Value = _manaAtual;
	}

	public bool TemMana(float custo)
	{
		return _manaAtual >= custo;
	}

	public bool GastarMana(float custo)
	{
		if (_manaAtual < custo)
			return false;

		_manaAtual = Mathf.Clamp(_manaAtual - custo, 0, ManaMaxima);
		Value = _manaAtual;
		return true;
	}

	public void RecuperarMana(float quantidade)
	{
		_manaAtual = Mathf.Clamp(_manaAtual + quantidade, 0, ManaMaxima);
		Value = _manaAtual;
	}
}
