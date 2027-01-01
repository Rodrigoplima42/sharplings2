// Exercício 19: O mesmo trabalho em dobro
//
// Cada consulta ao preço é cara, e são três produtos. Mas o programa faz mais
// consultas do que isso: Count percorre a sequência, e Sum percorre de novo.
//
// Faça o trabalho uma vez só e guarde o resultado.

int consultas = 0;
string[] produtos = ["pão", "queijo", "vinho"];

var precos = produtos.Select(ConsultarPreco); // TODO: guarde os valores já prontos

int quantos = precos.Count(p => p > 5);
int total = precos.Sum();

Teste.Igual(quantos, 2);
Teste.Igual(total, 40);
Teste.Igual(consultas, 3);

int ConsultarPreco(string produto)
{
    consultas++; // finge que vai até a loja
    return produto.Length * 5 - 10;
}
