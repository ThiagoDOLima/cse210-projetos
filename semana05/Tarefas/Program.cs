using System;


class Program
{
    static void Main(string[] args)
    {
        //Passo 1
        // Criar uma tarefa
        //Tarefa tarefa = new Tarefa(
        //    "Samuel Silva",
        //    "Multiplicação"
        //);

        // Obter o resumo
        //string resumo = tarefa.ObterResumo();

        // Exibir na tela
        //Console.WriteLine(resumo);

        //Tarefa
        Tarefa tarefa = new Tarefa(
            "Samuel Silva",
            "Programação"
        );

        Console.WriteLine("=== TAREFA SIMPLES ===");
        Console.WriteLine(tarefa.ObterResumo());



        // Passo 2
        TarefaDeMatematica matematica = new TarefaDeMatematica(
            "Thiago",
            "Matemática",
            "Capítulo 5",
            "1-10"
        );

        Console.WriteLine("\n=== TAREFA DE MATEMÁTICA ===");
        Console.WriteLine(matematica.ObterResumo());
        Console.WriteLine(matematica.ObterListaDeTarefas());

        //Tarefa da Redação
        TarefaDeRedacao redacao = new TarefaDeRedacao(
             "Thiago",
             "Português",
             "A importância da educação"
        );

        Console.WriteLine("\n=== TAREFA DE REDAÇÃO ===");
        Console.WriteLine(redacao.ObterResumo());
        Console.WriteLine(redacao.ObterInformacoesDaRedacao());

    }
}
