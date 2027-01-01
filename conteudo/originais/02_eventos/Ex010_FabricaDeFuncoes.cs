// Exercício 10: Uma função que devolve funções
//
// MultiplicarPor recebe um fator e devolve uma função que multiplica por ele.
// Só que toda função que sai daí multiplica por 2.

Func<int, int> triplo = MultiplicarPor(3);
Func<int, int> dezVezes = MultiplicarPor(10);

Teste.Igual(triplo(5), 15);
Teste.Igual(dezVezes(5), 50);

static Func<int, int> MultiplicarPor(int fator)
{
    return n => n * 2; // TODO: use o fator pedido
}
