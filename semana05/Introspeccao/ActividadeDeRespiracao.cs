using System;

// Herança a classe está herdando de atividade
public class AtividadeDeRespiracao : Atividade
{
    public AtividadeDeRespiracao()
    {
        _nome = "Respiração";
        _descricao = "Esta atividade ajudará você a relaxar, orientando sua respiração lentamente. Limpe sua mente e concentre-se na sua respiração.";
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        //Trabalhando com Tempo
        DateTime fim = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < fim)
        {
            Console.WriteLine();
            Console.Write("Inspire... ");
            ExibirContagemRegressiva(4);

            Console.WriteLine();
            Console.Write("Expire... ");
            ExibirContagemRegressiva(6);
            Console.WriteLine();
        }

        ExibirMensagemFinal();

    }
}