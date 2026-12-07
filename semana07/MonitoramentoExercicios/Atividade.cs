//Atividade

//Classe base abstrata

//Data • Duração • Distância • Velocidade • Ritmo

using System.ComponentModel;
using System.Data;

public abstract class Atividade
{
    //atributos privados, garantindo encapsulamento.
    private DateTime _data;
    private int _duracao;

    //Atividade(): construtor que recebe a data e a duração.
    public Atividade(DateTime data, int duracao)
    {
        _data = data;
        _duracao = duracao;

    }

    public int GetDuracao()
    {
        return _duracao;
    }
    //abstract: indica que a classe é abstrata e não será instanciada diretamente
    //ObterDistancia(), ObterVelocidade() e ObterRitmo(): 
    // métodos abstratos que serão implementados pelas classes derivadas
    public abstract double ObterDistancia();

    public abstract double ObterVelocidade();

    public abstract double ObterRitmo();
    //ObterResumo(): método compartilhado que monta o resumo de qualquer atividade.
    public virtual string ObterResumo()
    {
        return $"{_data:dd MMM yyyy} ({_duracao} min) - " +
               $"Distância {ObterDistancia():F1} km, " +
               $"Velocidade: {ObterVelocidade():F1} km/h, " +
               $"Ritmo: {ObterRitmo():F2} min por km";
    }

}
