// Exercício 35: Três buscas ao mesmo tempo
//
// O programa faz três buscas, uma depois da outra. Como nenhuma depende da
// outra, elas poderiam esperar juntas.
//
// A variável maximo guarda quantas buscas chegaram a ficar abertas ao mesmo
// tempo. Deveriam ser três.

int abertas = 0;
int maximo = 0;
int[] ids = [1, 2, 3];

List<int> precos = []; // TODO: comece todas e espere por todas
foreach (int id in ids) precos.Add(await Buscar(id));

Teste.MesmosItens(precos, [10, 20, 30]);
Teste.Igual(maximo, 3);

async Task<int> Buscar(int id)
{
    abertas++;
    maximo = Math.Max(maximo, abertas);
    await Task.Delay(50); // finge que vai até a internet
    Interlocked.Decrement(ref abertas); // abertas--, à prova de buscas que acabam juntas
    return id * 10;
}
