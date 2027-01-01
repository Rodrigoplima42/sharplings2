// Exercício 50: Mexer só no meio
//
// Dobrar altera os números que recebe. O programa quer dobrar só os dois do
// meio, mas o array continua igual: em um array, os colchetes com .. criam
// uma cópia.

int[] numeros = [1, 2, 3, 4];

Dobrar(numeros.AsSpan(1..3));

Teste.MesmosItens(numeros, [1, 4, 6, 4]);

static void Dobrar(Span<int> itens)
{
    for (int i = 0; i < itens.Length; i++) itens[i] *= 2;
}
