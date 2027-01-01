// Exercício 27: Olhando dentro do objeto
//
// Um padrão entre chaves confere as propriedades de um objeto. A loja anuncia
// frete grátis a partir de 100, mas quem gasta exatos 100 está pagando.

Teste.Igual(Frete(new Pedido("Olinda", 150)), 0);
Teste.Igual(Frete(new Pedido("Olinda", 100)), 0);
Teste.Igual(Frete(new Pedido("Recife", 40)), 10);
Teste.Igual(Frete(new Pedido("Olinda", 40)), 25);

static int Frete(Pedido pedido) => pedido switch
{
    { Total: > 100 } => 0, // TODO: inclua o próprio 100
    { Cidade: "Recife" } => 10,
    _ => 25,
};

record Pedido(string Cidade, int Total);
