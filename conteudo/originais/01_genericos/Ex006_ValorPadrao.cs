// Exercício 6: O vazio de qualquer tipo
//
// Procurar devolve o primeiro item que serve. Quando nenhum serve, devolve
// null. Mas T pode ser int, e um int nunca é null.

Teste.Igual(Procurar([5, 12, 20], n => n > 10), 12);
Teste.Igual(Procurar([5, 12, 20], n => n > 99), 0);
Teste.Igual(Procurar(["sol", "lua"], s => s == "mar"), null);

static T? Procurar<T>(List<T> itens, Func<T, bool> serve)
{
    foreach (T item in itens)
    {
        if (serve(item)) return item;
    }
    return null; // TODO: devolva o vazio próprio de cada tipo
}
