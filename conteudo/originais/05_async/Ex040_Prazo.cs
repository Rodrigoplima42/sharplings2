// Exercício 40: Não esperar para sempre
//
// O servidor demora demais. Depois de um prazo curto, o programa deveria
// desistir e usar outra resposta. Ele não desiste.
//
// O catch já está pronto. Falta quem lance a TimeoutException.

string resposta;

try
{
    resposta = await Perguntar(); // TODO: espere no máximo 100 milésimos
}
catch (TimeoutException)
{
    resposta = "desisti";
}

Teste.Igual(resposta, "desisti");

static async Task<string> Perguntar()
{
    await Task.Delay(2000);
    return "tarde demais";
}
