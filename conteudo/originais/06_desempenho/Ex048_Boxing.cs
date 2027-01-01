// Exercício 48: O valor embrulhado
//
// Calcular recebe uma interface. Desconto é um struct, e para caber em uma
// variável de interface ele precisa ser embrulhado em um objeto novo, a cada
// chamada.
//
// Um método genérico com a restrição recebe o struct sem embrulhar.

var desconto = new Desconto(10);
int preco = 0;

Teste.NaoAloca(() => preco = Calcular(200, desconto));
Teste.Igual(preco, 190);

static int Calcular(int valor, IRegra regra) // TODO: receba o tipo exato, com um genérico
{
    return regra.Aplicar(valor);
}

interface IRegra
{
    int Aplicar(int valor);
}

readonly struct Desconto(int reais) : IRegra
{
    public int Aplicar(int valor) => valor - reais;
}
