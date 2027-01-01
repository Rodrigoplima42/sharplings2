// Exercício 22: Listas dentro de listas
//
// Cada pedido tem uma lista de itens. O programa quer uma lista só, com tudo.
// Com Select, sai uma lista de listas.

Pedido[] pedidos =
[
    new("Ana", ["pão", "leite"]),
    new("Beto", ["café"]),
];

List<string> tudo = pedidos.Select(p => p.Itens).ToList(); // TODO: junte as listas

Teste.MesmosItens(tudo, ["pão", "leite", "café"]);

record Pedido(string Cliente, List<string> Itens);
