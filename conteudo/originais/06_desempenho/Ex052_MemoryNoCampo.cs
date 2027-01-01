// Exercício 52: A janela que não pode ser guardada
//
// Leitor quer guardar um pedaço de texto em um campo. Um Span só vive na pilha,
// e os campos de uma classe ficam no heap, então o compilador não deixa.
//
// Memory é a versão que pode ser guardada. Quando for ler, peça o Span dela.

var leitor = new Leitor("nome=Ana".AsMemory(5));

Teste.Igual(leitor.Tamanho, 3);
Teste.Igual(leitor.Primeira, 'A');

class Leitor(ReadOnlyMemory<char> texto)
{
    private readonly ReadOnlySpan<char> guardado = texto.Span; // TODO: guarde a Memory

    public int Tamanho => guardado.Length;
    public char Primeira => texto.Span[0];
}
