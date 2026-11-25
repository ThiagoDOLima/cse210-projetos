

public class TarefaDeMatematica : Tarefa //Tarefa indica que a classe herda de Tarefa
{
    private string _capitulo;
    private string _problemas;

    // construtor
    public TarefaDeMatematica(
        string nomeEstudante,
        string topico,
        string capitulo,
        string problemas
    ) : base(nomeEstudante, topico) //base nomeEstudante, topico chama o construtor da 
                                    //classe principal
    {
        _capitulo = capitulo;
        _problemas = problemas;
    }
    //Metodo para obeter o resultado 
    public string ObterListaDeTarefas()
    {
        return $"Capítulo: {_capitulo}\nProblemas: {_problemas}";
    }
}