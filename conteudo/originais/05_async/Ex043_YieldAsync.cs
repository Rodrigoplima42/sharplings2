// Exercício 43: Produzir aos poucos
//
// Leituras entrega uma medida por vez, com uma pausa entre elas. Ele usa await
// e também yield, e o tipo que promete devolver não combina com os dois.

List<int> recebidas = [];

await foreach (int leitura in Leituras()) recebidas.Add(leitura);

Teste.MesmosItens(recebidas, [21, 22, 23]);

static async Task<List<int>> Leituras() // TODO: uma sequência assíncrona de int
{
    for (int graus = 21; graus <= 23; graus++)
    {
        await Task.Delay(10);
        yield return graus;
    }
}
