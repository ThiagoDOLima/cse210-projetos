// Crie uma instância de Quadrado, chame os métodos ObterCor() e ObterArea() 
// e certifique-se de que eles retornem os valores esperados.


public class Quadrado : Forma
{
    private double _lado;

    public Quadrado(string cor, double lado) : base(cor)
    {
        _lado = lado;
    }

    // Observe o uso da palavra-chave override aqui
    public override double ObterArea()
    {
        return _lado * _lado;
    }
}