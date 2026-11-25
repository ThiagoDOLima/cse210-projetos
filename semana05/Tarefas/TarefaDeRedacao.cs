
public class TarefaDeRedacao : Tarefa
{
    private string _titulo;

    //contrutor
    public TarefaDeRedacao(
        string nomeEstudante,
        string topico,
        string titulo
    ) : base(nomeEstudante, topico) //base nomeEstudante, topico chama o construtor da 
                                    //classe principal
    {
        _titulo = titulo;
    }
    
    public string ObterInformacoesDaRedacao()
    {
        return $"Título: {_titulo}";
    }
}