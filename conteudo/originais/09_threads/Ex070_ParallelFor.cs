// Exercício 70: Cada um no seu lugar
//
// Parallel.For divide as voltas do laço entre várias threads. As voltas não
// acontecem em ordem, e todas usam a variável posicao para saber onde guardar.
//
// Cada volta já sabe qual é o seu lugar.

int[] quadrados = new int[40];
int posicao = 0;
var opcoes = new ParallelOptions { MaxDegreeOfParallelism = 4 };

Parallel.For(0, quadrados.Length, opcoes, i =>
{
    int lugar = posicao;
    Thread.Sleep(2); // finge uma conta demorada
    posicao = lugar + 1;
    quadrados[lugar] = i * i; // TODO: guarde no lugar desta volta
});

Teste.MesmosItens(quadrados, Enumerable.Range(0, 40).Select(n => n * n));
