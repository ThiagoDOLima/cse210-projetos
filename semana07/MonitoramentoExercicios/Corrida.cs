//Corrida Distância percorrida

// Herança
public class Corrida : Atividade
{
    private double _distancia;

    //Construtor usei a base ( data e duracao)
    public Corrida(DateTime data, int duracao, double distancia)
        : base(data, duracao)
    {
        _distancia = distancia;
    }
    // Sobrescrita de métodos
    public double Getdistancia()
    {
        return _distancia;
    }

    public override double ObterDistancia()
    {
        return _distancia;
    }

    public override double ObterVelocidade()
    {
        return (_distancia / GetDuracao()) * 60;
    }

    public override double ObterRitmo()
    {
        return GetDuracao() / _distancia;
    }
}

//Distância (km) = voltas de natação * 50 / 1000

