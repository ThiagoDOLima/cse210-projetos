
public class MetaSimples : Meta
{
    private bool _estaConcluida;

    public MetaSimples(
        string nome,
        string descricao,
        int pontos,
        bool estaConcluida = false
    ) : base(nome, descricao, pontos)
    {
        _estaConcluida = estaConcluida;
    }

    public override int RegistrarEvento()
    {
        if (_estaConcluida)
        {
            return 0;
        }

        _estaConcluida = true;

        return Pontos;
    }

    public override bool EstaConcluida()
    {
        return _estaConcluida;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"Simples|{Codificar(Nome)}|{Codificar(Descricao)}|{Pontos}|{_estaConcluida}";
    }

    public override string ObterDetalhesEmTexto()
    {
        string status = _estaConcluida ? "[X]" : "[ ]";

        return $"{status} {base.ObterDetalhesEmTexto()}";
    }
}
