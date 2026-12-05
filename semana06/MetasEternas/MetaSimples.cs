
public class MetaSimples : Meta
{
    private bool _estaConcluida;

    public MetaSimples(string nome, string descricao, string pontos)
        : base(nome, descricao, pontos)
    {
    }

    public override void RegistrarEvento()
    {
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return string.Empty;
    }
}
