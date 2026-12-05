
public class Meta
{
    private string _nome;
    private string _descricao;
    private string _pontos;

    public Meta(string nome, string descricao, string pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public virtual void RegistrarEvento()
    {
    }

    public virtual bool EstaConcluida()
    {
        return false;
    }

    public virtual string ObterDetalhesEmTexto()
    {
        return string.Empty;
    }

    public virtual string ObterRepresentacaoEmTexto()
    {
        return string.Empty;
    }
}
