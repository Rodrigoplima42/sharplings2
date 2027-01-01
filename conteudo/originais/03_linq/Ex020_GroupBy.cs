// Exercício 20: Vendas por cidade
//
// O relatório deveria mostrar quanto cada cidade vendeu. Está mostrando
// quantas vendas ela fez.

Venda[] vendas =
[
    new("Recife", 30), new("Natal", 50), new("Recife", 20), new("Belém", 10), new("Natal", 5),
];

var relatorio = vendas
    .GroupBy(v => v.Cidade)
    .Select(g => $"{g.Key}: {g.Count()}"); // TODO: some os valores do grupo

Teste.MesmosItens(relatorio, ["Recife: 50", "Natal: 55", "Belém: 10"]);

record Venda(string Cidade, int Valor);
