// Exercício 2: O que T sabe fazer
//
// Maior compara dois valores de um tipo qualquer. O compilador reclama: T pode
// ser um tipo que nem tem ordem, e portanto nem tem CompareTo.
//
// Uma restrição (where) limita os tipos aceitos. Em troca, o método pode usar
// o que esses tipos garantem. Os que têm ordem assinam IComparable<T>.

Teste.Igual(Maior(3, 8), 8);
Teste.Igual(Maior("banana", "abacate"), "banana");

static T Maior<T>(T a, T b) // TODO: exija que T seja comparável
{
    return a.CompareTo(b) > 0 ? a : b;
}
