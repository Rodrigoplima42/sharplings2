// Exercício 38: Duas falhas, um aviso só
//
// Duas tarefas falham, e o programa deveria registrar os dois motivos. O await
// lança só o primeiro erro.
//
// A tarefa do WhenAll, porém, guarda todos em Exception.

List<string> motivos = [];
Task todas = Task.WhenAll(Falhar("sem rede"), Falhar("disco cheio"));

try
{
    await todas;
}
catch (Exception)
{
    foreach (var erro in todas.Exception!.InnerExceptions) motivos.Add(erro.Message);
}

Teste.MesmosItens(motivos.Order(), ["disco cheio", "sem rede"]); // em ordem alfabética

static async Task Falhar(string motivo)
{
    await Task.Delay(20);
    throw new InvalidOperationException(motivo);
}
