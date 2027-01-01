// Exercício 31: Um comando com quantos números vier
//
// O programa entende comandos como "somar 1 2 3". O padrão atual só aceita um
// comando com uma palavra e um número.
//
// Em um padrão de lista, .. quer dizer "o que houver aqui", e pode ser guardado
// em uma variável.

Teste.Igual(Executar("limpar"), 0);
Teste.Igual(Executar("somar 1 2 3"), 6);
Teste.Igual(Executar("somar 40 2"), 42);
Teste.Igual(Executar("dançar"), -1);

static int Executar(string linha) => linha.Split(' ') switch
{
    ["limpar"] => 0,
    ["somar", var numeros] => numeros.Sum(int.Parse), // TODO: guarde todos os que vierem
    _ => -1,
};
