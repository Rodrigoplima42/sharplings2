// Exercício 54: Um objeto que se descreve
//
// NomesDe deveria listar as propriedades de qualquer tipo, sem conhecê-lo de
// antemão. A lista vem vazia, porque o método está procurando outra coisa.

Teste.MesmosItens(NomesDe(typeof(Livro)), ["Titulo", "Paginas"]);
Teste.MesmosItens(NomesDe(typeof(Autor)), ["Nome"]);

static List<string> NomesDe(Type tipo)
{
    return tipo.GetFields().Select(c => c.Name).ToList(); // TODO: procure as propriedades
}

class Livro
{
    public string Titulo { get; set; } = "";
    public int Paginas { get; set; }
}

class Autor
{
    public string Nome { get; set; } = "";
}
