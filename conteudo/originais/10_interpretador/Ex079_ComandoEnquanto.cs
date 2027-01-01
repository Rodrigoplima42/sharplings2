// Exercício 79: Projeto: repetir
//
// O comando enquanto deveria repetir o corpo até a condição ficar falsa. Está
// rodando uma vez só, como o se.

var barbatana = new Barbatana();
barbatana.Executar(new Guardar("n", new Numero(3)));
barbatana.Executar(new Enquanto(new Nome("n"),
[
    new Mostrar(new Nome("n")),
    new Guardar("n", new Conta(new Nome("n"), "-", new Numero(1))),
]));

Teste.MesmosItens(barbatana.Saida, [3, 2, 1]);

class Barbatana
{
    private readonly Dictionary<string, int> memoria = [];
    public List<int> Saida { get; } = [];

    public void Executar(Comando comando)
    {
        switch (comando)
        {
            case Mostrar(var valor):
                Saida.Add(Calcular(valor));
                break;
            case Guardar(var nome, var valor):
                memoria[nome] = Calcular(valor);
                break;
            case Enquanto(var condicao, var corpo):
                if (Calcular(condicao) != 0) corpo.ForEach(Executar); // TODO: repita
                break;
        }
    }

    private int Calcular(Expressao e) => e switch
    {
        Numero(var valor) => valor,
        Nome(var nome) => memoria[nome],
        Conta(var a, "-", var b) => Calcular(a) - Calcular(b),
        _ => throw new InvalidOperationException($"não sei calcular {e}"),
    };
}

abstract record Comando;
record Mostrar(Expressao Valor) : Comando;
record Guardar(string Nome, Expressao Valor) : Comando;
record Enquanto(Expressao Condicao, List<Comando> Corpo) : Comando;

abstract record Expressao;
record Numero(int Valor) : Expressao;
record Nome(string Texto) : Expressao;
record Conta(Expressao Esquerda, string Sinal, Expressao Direita) : Expressao;
