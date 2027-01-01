// Exercício 37: O catch que não pega nada
//
// Se baixar falhar, o programa deveria usar o texto reserva. Há um try, mas a
// exceção escapa.
//
// Return sem await só passa a promessa adiante. A falha acontece depois,
// quando o método já saiu do try.

string texto = await BaixarOuReserva();

Teste.Igual(texto, "reserva");

static async Task<string> BaixarOuReserva()
{
    Task<string> tarefa;
    try { tarefa = Baixar(); } // TODO: espere aqui dentro, e não lá fora
    catch (TimeoutException) { return "reserva"; }
    return await tarefa;
}

static async Task<string> Baixar()
{
    await Task.Delay(30);
    throw new TimeoutException("o servidor não respondeu");
}
