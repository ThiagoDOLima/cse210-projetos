//Essa classe permite registrar uma meta várias vezes até alcançar uma quantidade definida.

//Exemplo: ir ao templo 10 vezes, receber 50 pontos por visita e um bônus de 500 pontos ao completar as 10 visitas.


public class MetaDeListaDeTarefas : Meta
{
    private int _concluidas;
    private int _total;
    private int _bonus;

    public MetaDeListaDeTarefas(
        string nome,
        string descricao,
        int pontos,
        int total,
        int bonus,
        int concluidas = 0
    ) : base(nome, descricao, pontos)
    {
        _total = total;
        _bonus = bonus;
        _concluidas = concluidas;
    }

    public override int RegistrarEvento()
    {
        if (_concluidas >= _total)
        {
            return 0;
        }

        _concluidas++;

        int pontosGanhos = Pontos;

        if (_concluidas == _total)
        {
            pontosGanhos += _bonus;
        }

        return pontosGanhos;
    }

    public override bool EstaConcluida()
    {
        return _concluidas >= _total;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"Lista|{Codificar(Nome)}|{Codificar(Descricao)}|{Pontos}|{_total}|{_bonus}|{_concluidas}";
    }

    public override string ObterDetalhesEmTexto()
    {
        string status = EstaConcluida() ? "[X]" : "[ ]";

        return $"{status} {base.ObterDetalhesEmTexto()} - Concluída {_concluidas}/{_total} vezes - Bônus: {_bonus}";
    }
}


