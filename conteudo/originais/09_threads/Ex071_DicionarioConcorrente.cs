// Exercício 71: Nem o dicionário seguro salva
//
// Quatro threads contam palavras em um ConcurrentDictionary, que aguenta várias
// threads ao mesmo tempo. Mesmo assim a contagem sai errada.
//
// Cada operação é segura, mas ler e depois guardar são duas operações.

using System.Collections.Concurrent;

var contagem = new ConcurrentDictionary<string, int>();
using var largada = new Barrier(4); // faz as quatro começarem juntas

var threads = Enumerable.Range(0, 4).Select(_ => new Thread(Contar)).ToList();
threads.ForEach(t => t.Start());
threads.ForEach(t => t.Join());

Teste.Igual(contagem["mar"], 80);

void Contar()
{
    largada.SignalAndWait();
    for (int i = 0; i < 20; i++)
    {
        contagem.TryGetValue("mar", out int atual); // TODO: leia e some em uma operação só
        Thread.Sleep(1); // dá tempo de outra thread chegar
        contagem["mar"] = atual + 1;
    }
}
