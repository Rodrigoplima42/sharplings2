// Exercício 24: Quem ficou de fora
//
// O relatório deveria listar todos os clientes, até os que não compraram nada.
// A Caia sumiu, porque o Join só mostra quem tem par.

Cliente[] clientes = [new(1, "Ana"), new(2, "Beto"), new(3, "Caia")];
Compra[] compras = [new(1, 40), new(2, 15)];

var linhas = clientes.Join(compras, // TODO: mantenha também quem não tem par
    cliente => cliente.Id,
    compra => compra.ClienteId,
    (cliente, compra) => $"{cliente.Nome}: {compra?.Valor ?? 0}");

Teste.MesmosItens(linhas, ["Ana: 40", "Beto: 15", "Caia: 0"]);

record Cliente(int Id, string Nome);
record Compra(int ClienteId, int Valor);
