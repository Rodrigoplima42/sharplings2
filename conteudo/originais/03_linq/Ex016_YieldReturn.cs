// Exercício 16: Uma sequência que não acaba
//
// Naturais deveria entregar 1, 2, 3... para sempre, um número por vez. Com um
// return comum, o método acabaria no primeiro.
//
// yield return entrega um valor e fica parado ali. Quando pedirem o próximo,
// ele continua da linha seguinte.

Teste.MesmosItens(Naturais().Take(4), [1, 2, 3, 4]);
Teste.Igual(Naturais().First(n => n * n > 50), 8);

static IEnumerable<int> Naturais()
{
    int n = 1;
    while (true)
    {
        return n; // TODO: entregue o número sem sair do método
        n++;
    }
}
