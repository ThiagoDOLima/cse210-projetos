// Repita os passos acima para as classes Retangulo e Circulo, 
// colocando cada uma em seus próprios arquivos, armazenando as 
// variáveis necessárias e sobrescrevendo ObterArea() para cada uma.
//Teste essas classes novamente no Main e certifique-se de que 
// funcionam conforme o esperado.


public class Retangulo : Forma
{
    private double _comprimento;
    private double _largura;

    public Retangulo(string cor, double comprimento, double largura) : base(cor)
    {
        _comprimento = comprimento;
        _largura = largura;
    }

    // Observe o uso da palavra-chave override aqui
    public override double ObterArea()
    {
        return _comprimento * _largura;
    }
}