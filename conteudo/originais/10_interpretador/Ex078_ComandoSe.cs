// Exercício 78: Projeto: decidir
//
// O comando se tem uma condição e um corpo. Ele deveria rodar o corpo só quando
// a condição for verdadeira, mas roda sempre.
//
// Na Barbatana, uma comparação vale 1 se for verdadeira e 0 se for falsa.

var barbatana = new Barbatana();
var verdadeira = new Conta(new Numero(5), ">", new Numero(3));
var falsa = new Conta(new Numero(5), ">", new Numero(8));
barbatana.Executar(new Se(verdadeira, [new Mostrar(new Numero(1))]));
barbatana.Executar(new Se(falsa, [new Mostrar(new Numero(2))]));

Teste.MesmosItens(barbatana.Saida, [1]);

class Barbatana
{
    public List<int> Saida { get; } = [];

    public void Executar(Comando comando)
    {
        switch (comando)
        {
            case Mostrar(var valor):
                Saida.Add(Calcular(valor));
                break;
            case Se(var condicao, var corpo):
                corpo.ForEach(Executar); // TODO: só se a condição não valer 0
                break;
        }
    }

    private static int Calcular(Expressao e) => e switch
    {
        Numero(var valor) => valor,
        Conta(var a, ">", var b) => Calcular(a) > Calcular(b) ? 1 : 0,
        _ => throw new InvalidOperationException($"não sei calcular {e}"),
    };
}

abstract record Comando;
record Mostrar(Expressao Valor) : Comando;
record Se(Expressao Condicao, List<Comando> Corpo) : Comando;

abstract record Expressao;
record Numero(int Valor) : Expressao;
record Conta(Expressao Esquerda, string Sinal, Expressao Direita) : Expressao;
