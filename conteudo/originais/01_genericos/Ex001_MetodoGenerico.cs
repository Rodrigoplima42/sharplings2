// Exercício 1: Um método para qualquer tipo
//
// Ultimo devolve o último item de uma lista, mas só aceita listas de int. A
// lógica seria a mesma para textos, datas ou qualquer outra coisa.
//
// Um método também pode ter um tipo em aberto, entre < > depois do nome.

List<int> notas = [7, 9, 10];
List<string> nomes = ["Ana", "Beto"];

Teste.Igual(Ultimo(notas), 10);
Teste.Igual(Ultimo(nomes), "Beto");

static int Ultimo(List<int> itens) // TODO: troque o int por um tipo em aberto
{
    return itens[^1];
}
