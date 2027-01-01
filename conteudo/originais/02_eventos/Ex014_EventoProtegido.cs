// Exercício 14: De fora, só entrar ou sair
//
// Duas partes do programa querem saber quando a loja vende. A segunda usou =,
// que jogaria fora a inscrição da primeira.
//
// É para impedir isso que existe a palavra event: de fora da classe, ela só
// aceita += e -=.

var loja = new Loja();
decimal caixa = 0;
int vendas = 0;

loja.Vendeu += valor => caixa += valor;
loja.Vendeu = valor => vendas++; // TODO: inscreva-se sem tirar os outros

loja.Vender(30m);
loja.Vender(12m);

Teste.Igual(caixa, 42m);
Teste.Igual(vendas, 2);

class Loja
{
    public event Action<decimal>? Vendeu;

    public void Vender(decimal valor) => Vendeu?.Invoke(valor);
}
