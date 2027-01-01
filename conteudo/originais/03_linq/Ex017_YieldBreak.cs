// Exercício 17: Hora de parar
//
// AteNegativo devolve as medidas até aparecer um valor negativo, que indica
// que o sensor quebrou. Dali em diante, nada mais é confiável.
//
// O método está só pulando os negativos, e aproveita o que vem depois.

int[] medidas = [12, 15, -1, 14, 90];

Teste.MesmosItens(AteNegativo(medidas), [12, 15]);

static IEnumerable<int> AteNegativo(IEnumerable<int> valores)
{
    foreach (int valor in valores)
    {
        if (valor < 0) continue; // TODO: encerre a sequência
        yield return valor;
    }
}
