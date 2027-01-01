// Exercício 44: No máximo duas por vez
//
// São seis downloads. Todos de uma vez derrubariam o servidor; um por vez
// demoraria muito. O combinado são dois ao mesmo tempo.
//
// Um SemaphoreSlim(2) é um porteiro com duas fichas. Falta usá-lo.

int abertos = 0;
int maximo = 0;
var porteiro = new SemaphoreSlim(2);

await Task.WhenAll(Enumerable.Range(1, 6).Select(BaixarComLimite));

Teste.Igual(maximo, 2);

async Task BaixarComLimite(int id)
{
    await porteiro.WaitAsync();
    try { await Baixar(id); }
    finally { porteiro.Release(); }
}

async Task Baixar(int id)
{
    maximo = Math.Max(maximo, Interlocked.Increment(ref abertos)); // mais um aberto
    await Task.Delay(30);
    Interlocked.Decrement(ref abertos); // menos um
}
