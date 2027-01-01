// Exercício 76: Projeto: a multiplicação vem antes
//
// Agora o interpretador monta a árvore sozinho. Soma lê os dois lados de um + e
// de um -. Só que, do lado direito, ela lê apenas um valor, e em 2 + 3 * 4 a
// multiplicação fica de fora.

Teste.Igual(Resolver("7"), 7);
Teste.Igual(Resolver("10 - 2 - 3"), 5);
Teste.Igual(Resolver("2 + 3 * 4"), 14);
Teste.Igual(Resolver("( 2 + 3 ) * 4"), 20);

static int Resolver(string codigo) => Calcular(new Leitor(codigo.Split(' ')).Soma());

static int Calcular(Expressao e) => e switch
{
    Numero(var valor) => valor,
    Conta(var a, "+", var b) => Calcular(a) + Calcular(b),
    Conta(var a, "-", var b) => Calcular(a) - Calcular(b),
    Conta(var a, "*", var b) => Calcular(a) * Calcular(b),
    _ => throw new InvalidOperationException($"não sei calcular {e}"),
};

class Leitor(string[] pecas)
{
    private int posicao;

    private string Atual => posicao < pecas.Length ? pecas[posicao] : "";
    private string Avancar() => pecas[posicao++];

    public Expressao Soma()
    {
        var esquerda = Produto();
        while (Atual is "+" or "-")
        {
            string sinal = Avancar();
            esquerda = new Conta(esquerda, sinal, Valor()); // TODO: pode ser um produto
        }
        return esquerda;
    }

    private Expressao Produto()
    {
        var esquerda = Valor();
        while (Atual == "*")
        {
            string sinal = Avancar();
            esquerda = new Conta(esquerda, sinal, Valor());
        }
        return esquerda;
    }

    private Expressao Valor()
    {
        string peca = Avancar();
        if (peca != "(") return new Numero(int.Parse(peca));
        var dentro = Soma();
        Avancar(); // o )
        return dentro;
    }
}

abstract record Expressao;
record Numero(int Valor) : Expressao;
record Conta(Expressao Esquerda, string Sinal, Expressao Direita) : Expressao;
