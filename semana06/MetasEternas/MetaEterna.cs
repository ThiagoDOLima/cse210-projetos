//Uma meta eterna nunca é concluída. O usuário pode registrá-la várias vezes.

//Exemplo: estudar as escrituras todos os dias e ganhar 100 pontos por registro.
public class MetaEterna : Meta
{
    public MetaEterna(
        string nome,
        string descricao,
        int pontos
    ) : base(nome, descricao, pontos)
    {
    }

    public override int RegistrarEvento()
    {
        return Pontos;
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"Eterna|{Codificar(Nome)}|{Codificar(Descricao)}|{Pontos}";
    }

    public override string ObterDetalhesEmTexto()
    {
        return $"[∞] {base.ObterDetalhesEmTexto()}";
    }
}
