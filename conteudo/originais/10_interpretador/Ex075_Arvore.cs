// Exercício 75: Projeto: calcular uma árvore
//
// A conta 2 + 3 * 4 vira uma árvore: uma soma, com o 2 de um lado e uma
// multiplicação do outro. Para calcular uma conta, calcula-se cada lado antes.
//
// Calcular já sabe resolver números. Falta a multiplicação.

var conta = new Conta(new Numero(2), '+', new Conta(new Numero(3), '*', new Numero(4)));

Teste.Igual(Calcular(new Numero(7)), 7);
Teste.Igual(Calcular(conta), 14);

static int Calcular(Expressao e) => e switch
{
    Numero(var valor) => valor,
    Conta(var a, '+', var b) => Calcular(a) + Calcular(b),
    Conta(var a, '-', var b) => Calcular(a) - Calcular(b),
    Conta(var a, '*', var b) => 0, // TODO: calcule os dois lados e multiplique
    _ => throw new InvalidOperationException($"não sei calcular {e}"),
};

abstract record Expressao;
record Numero(int Valor) : Expressao;
record Conta(Expressao Esquerda, char Sinal, Expressao Direita) : Expressao;
