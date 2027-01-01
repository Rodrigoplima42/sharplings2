// Exercício 4: Somar qualquer número
//
// Somar deveria servir para int, decimal e qualquer outro número. A restrição
// atual, struct, só diz que T é um valor, e um valor pode ser até uma data.
//
// Os números do .NET assinam INumber<T>, que garante +, -, Zero e o resto.

using System.Numerics;

Teste.Igual(Somar([1, 2, 3]), 6);
Teste.Igual(Somar([1.50m, 2.25m]), 3.75m);

static T Somar<T>(List<T> itens) where T : struct // TODO: exija um número
{
    T total = T.Zero;
    foreach (T item in itens) total += item;
    return total;
}
