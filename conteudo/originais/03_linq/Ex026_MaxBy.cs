// Exercício 26: O mais caro, e não o preço
//
// O programa quer saber qual é o produto mais caro. O Max devolve só o maior
// preço, e o preço não diz de quem ele é.

Produto[] produtos = [new("caneta", 3), new("mochila", 120), new("caderno", 25)];

Produto? maisCaro = produtos.Max(p => p.Preco); // TODO: traga o produto inteiro

Teste.Igual(maisCaro?.Nome, "mochila");

record Produto(string Nome, int Preco);
