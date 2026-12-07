// Natação Número de voltas

using System.Data;

// Aqui e a Herança

public class Natacao : Atividade
{
    private double _voltas;

    // Construtor
    public Natacao(DateTime data, int duracao, double voltas)
        : base(data, duracao)
    {
        _voltas = voltas;
    }

    // Método auxiliar
    public double GetVoltas()
    {
        return _voltas;
    }

    // Sobrescrita dos métodos
    public override double ObterDistancia()
    {
        return (_voltas * 50) / 1000;
    }

    public override double ObterVelocidade()
    {
        return (ObterDistancia() / GetDuracao()) * 60;
    }

    public override double ObterRitmo()
    {
        return GetDuracao() / ObterDistancia();
    }
}
