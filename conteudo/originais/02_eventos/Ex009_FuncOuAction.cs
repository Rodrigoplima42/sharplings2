// Exercício 9: Func devolve, Action não
//
// Transformar aplica uma função a cada item e guarda o que ela devolve. O tipo
// do parâmetro, porém, é o de uma função que não devolve nada.
//
// Func<A, B> recebe A e devolve B. Action<A> só recebe A.

List<int> dobros = Transformar([1, 2, 3], n => n * 2);

Teste.MesmosItens(dobros, [2, 4, 6]);

static List<int> Transformar(List<int> itens, Action<int> funcao) // TODO: o tipo da função
{
    List<int> resultado = [];
    foreach (int item in itens) resultado.Add(funcao(item));
    return resultado;
}
