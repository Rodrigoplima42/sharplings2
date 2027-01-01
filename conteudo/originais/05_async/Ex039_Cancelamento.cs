// Exercício 39: Um pedido para parar
//
// Depois de três itens, alguém pede para cancelar. O método recebe o aviso no
// parâmetro token, mas nunca olha para ele, e vai até o fim.
//
// O cancelamento em C# é um pedido: o método precisa conferir se foi feito.

int feitos = 0;
using var fonte = new CancellationTokenSource();

await Teste.LancaAsync<OperationCanceledException>(() => Processar(10, fonte.Token));
Teste.Igual(feitos, 3);

async Task Processar(int itens, CancellationToken token)
{
    for (int i = 0; i < itens; i++)
    {
        // TODO: se pediram para cancelar, lance a exceção de cancelamento
        await Task.Yield();
        feitos++;
        if (feitos == 3) fonte.Cancel(); // finge que alguém apertou o botão
    }
}
