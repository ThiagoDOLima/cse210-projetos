
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Criando uma lista de atividades
        List<Atividade> atividades = new List<Atividade>();

        // Criando uma atividade de cada tipo
        Corrida corrida = new Corrida(
            new DateTime(2026, 12, 3), 30, 5.0);

        Ciclismo ciclismo = new Ciclismo(
            new DateTime(2026, 12, 3), 45, 20.0);

        Natacao natacao = new Natacao(
            new DateTime(2026, 12, 3), 40, 20);

        // Adicionando todas na mesma lista
        atividades.Add(corrida);
        atividades.Add(ciclismo);
        atividades.Add(natacao);

        // Percorrendo a lista
        foreach (Atividade atividade in atividades)
        {
            Console.WriteLine(atividade.ObterResumo());
            Console.WriteLine();
        }
    }
}
