// Exercício 45: Fechar também demora
//
// A conexão se despede do servidor antes de fechar, e isso demora. Ela assina
// IAsyncDisposable, e um using comum não sabe esperar.

List<string> registro = [];

await Trabalhar();

Teste.MesmosItens(registro, ["trabalhou", "despediu-se"]);

async Task Trabalhar()
{
    using var conexao = new Conexao(registro); // TODO: espere a despedida
    registro.Add("trabalhou");
}

class Conexao(List<string> registro) : IAsyncDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Delay(20);
        registro.Add("despediu-se");
    }
}
