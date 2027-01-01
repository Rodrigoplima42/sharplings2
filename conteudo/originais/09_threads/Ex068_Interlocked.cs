// Exercício 68: Somar em um passo só
//
// Quatro threads somam 20 cada uma na mesma variável, e o total deveria ser 80.
// Mas um total++ não é um passo só: lê, soma e guarda. Aqui os passos estão
// escritos separados, para você ver onde outra thread se mete.
//
// A classe Interlocked faz tudo de uma vez, sem deixar ninguém entrar no meio.

int total = 0;
using var largada = new Barrier(4); // faz as quatro começarem juntas

var threads = Enumerable.Range(0, 4).Select(_ => new Thread(Contar)).ToList();
threads.ForEach(t => t.Start());
threads.ForEach(t => t.Join());

Teste.Igual(total, 80);

void Contar()
{
    largada.SignalAndWait();
    for (int i = 0; i < 20; i++)
    {
        int novo = total + 1; // TODO: troque estas três linhas por um passo só
        Thread.Sleep(1);
        total = novo;
    }
}
