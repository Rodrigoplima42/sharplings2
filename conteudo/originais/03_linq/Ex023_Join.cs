// Exercício 23: Ligando duas listas
//
// Cada pedido guarda só o número do cliente. O nome está em outra lista. O
// Join liga as duas por um valor em comum, mas está comparando o número do
// cliente com o número do pedido.

Cliente[] clientes = [new(1, "Ana"), new(2, "Beto")];
Pedido[] pedidos = [new(1, 2, "café"), new(2, 1, "bolo"), new(3, 2, "chá")];

var linhas = pedidos.Join(clientes,
    pedido => pedido.Id, // TODO: o valor que liga o pedido ao cliente
    cliente => cliente.Id,
    (pedido, cliente) => $"{cliente.Nome}: {pedido.Item}");

Teste.MesmosItens(linhas, ["Beto: café", "Ana: bolo", "Beto: chá"]);

record Cliente(int Id, string Nome);
record Pedido(int Id, int ClienteId, string Item);
