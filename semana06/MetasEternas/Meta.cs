
using System;
using System.Text;

public abstract class Meta
{
    private string _nome;
    private string _descricao;
    private int _pontos;

    public Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public string Nome
    {
        get { return _nome; }
    }

    public string Descricao
    {
        get { return _descricao; }
    }

    public int Pontos
    {
        get { return _pontos; }
    }

    public abstract int RegistrarEvento();

    public abstract bool EstaConcluida();

    public virtual string ObterDetalhesEmTexto()
    {
        return $"{_nome} - {_descricao} - {_pontos} pontos";
    }

    public abstract string ObterRepresentacaoEmTexto();

    protected static string Codificar(string texto)
    {
        return Convert.ToBase64String(
            Encoding.UTF8.GetBytes(texto)
        );
    }

    public static string Decodificar(string texto)
    {
        return Encoding.UTF8.GetString(
            Convert.FromBase64String(texto)
        );
    }
}
