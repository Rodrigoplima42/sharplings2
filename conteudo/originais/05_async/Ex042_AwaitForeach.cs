// Exercício 42: Uma sequência que demora
//
// As páginas chegam uma por vez, e cada uma demora. Um foreach comum não sabe
// esperar entre um item e outro.

List<string> lidas = [];

foreach (string pagina in Paginas()) // TODO: espere por cada item
{
    lidas.Add(pagina);
}

Teste.MesmosItens(lidas, ["página 1", "página 2", "página 3"]);

static async IAsyncEnumerable<string> Paginas()
{
    for (int i = 1; i <= 3; i++)
    {
        await Task.Delay(10); // finge que baixa a página
        yield return $"página {i}";
    }
}
