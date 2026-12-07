// Ciclismo Velocidade média

public class Ciclismo : Atividade
{
    private double _velocidade;

    public Ciclismo(DateTime data, int duracao, double velocidade)
        : base(data, duracao)
    {
        _velocidade = velocidade;
    }

    public double GetVelocidade()
    {
        return _velocidade;
    }

    public override double ObterVelocidade()
    {
        return _velocidade;
    }

    public override double ObterDistancia()
    {
        return (_velocidade * GetDuracao()) / 60;
    }

    public override double ObterRitmo()
    {
        return 60 / _velocidade;
    }
}