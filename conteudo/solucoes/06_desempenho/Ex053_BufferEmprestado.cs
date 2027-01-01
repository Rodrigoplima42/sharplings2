// Exercício 53: O array que veio grande demais
//
// Pegar arrays emprestados evita criar um novo a cada vez. Só que o ArrayPool
// entrega um array de pelo menos o tamanho pedido, e quase sempre maior.
//
// A conta está usando as posições que sobram.

using System.Buffers;

Teste.Igual(Menor(3), 10);

static int Menor(int quantos)
{
    int[] buffer = ArrayPool<int>.Shared.Rent(quantos);
    try
    {
        Array.Clear(buffer);
        for (int i = 0; i < quantos; i++) buffer[i] = 10 + i;

        int menor = int.MaxValue;
        foreach (int n in buffer.AsSpan(0, quantos)) menor = Math.Min(menor, n);
        return menor;
    }
    finally
    {
        ArrayPool<int>.Shared.Return(buffer);
    }
}
