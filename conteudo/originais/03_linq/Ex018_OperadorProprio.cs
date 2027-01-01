// Exercício 18: O seu operador de LINQ
//
// O LINQ é feito de métodos de extensão com yield, e você pode criar os seus.
// ACada(3) deveria deixar passar um item a cada três: o primeiro, o quarto, o
// sétimo...
//
// Por enquanto passam todos.

string[] dias = ["seg", "ter", "qua", "qui", "sex", "sáb", "dom"];

Teste.MesmosItens(dias.ACada(3), ["seg", "qui", "dom"]);
Teste.MesmosItens(dias.Where(d => d != "seg").ACada(2), ["ter", "qui", "sáb"]);

static class MeuLinq
{
    public static IEnumerable<T> ACada<T>(this IEnumerable<T> itens, int passo)
    {
        int posicao = 0;
        foreach (T item in itens)
        {
            yield return item; // TODO: só nas posições 0, passo, 2 * passo...
            posicao++;
        }
    }
}
