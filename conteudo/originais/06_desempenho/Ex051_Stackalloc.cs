// Exercício 51: Um rascunho na pilha
//
// Contar os algarismos de um número precisa de dez posições, só durante o
// método. O new int[10] cria um array no heap a cada chamada, e alguém terá de
// recolhê-lo depois.
//
// Um rascunho pequeno pode ficar na pilha, que se limpa sozinha.

int repetidos = 0;

Teste.NaoAloca(() => repetidos = MaiorRepeticao(7747));
Teste.Igual(repetidos, 3);

static int MaiorRepeticao(int numero)
{
    Span<int> vezes = new int[10]; // TODO: reserve o espaço na pilha
    int maior = 0;
    for (int resto = numero; resto > 0; resto /= 10)
    {
        maior = Math.Max(maior, ++vezes[resto % 10]);
    }
    return maior;
}
