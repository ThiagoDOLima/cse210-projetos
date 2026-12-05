/*
CRIATIVIDADE E FUNCIONALIDADES ADICIONAIS:
 Foi implementado um sistema de níveis para o jogador.
 A cada 500 pontos acumulados, o jogador sobe um nível.

 Essa funcionalidade foi adicionada para tornar
 o acompanhamento das metas mais divertido e motivador.

O programa também apresenta mensagens de incentivo
 quando o usuário registra suas metas.
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();

        gerenciador.Iniciar();
    }
}
