using System.Diagnostics.Contracts;

public class Tarefa
{
    // Atributos privados
    private string _nomeEstudante;
    private string _topico;

    //contrutor
    public Tarefa(string nomeEstudante, string topico)
    {
        _nomeEstudante = nomeEstudante;
        _topico = topico;
    }

    //Método para obter o resultado
    public string ObterResumo()
    {
        return $" {_nomeEstudante} - {_topico}";
    }
}