
public class MetaDeListaDeTarefas : Meta
{
    private int _concluidas;
    private int _total;
    private int _bonus;

    public MetaDeListaDeTarefas(
        string nome,
        string descricao,
        string pontos,
        int total,
        int bonus)
        : base(nome, descricao, pontos)
    {
        _total = total;
        _bonus = bonus;
    }

    public override void RegistrarEvento()
    {
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterDetalhesEmTexto()
    {
        return string.Empty;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return string.Empty;
    }
}
