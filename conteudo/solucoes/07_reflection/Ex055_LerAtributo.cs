// Exercício 55: Etiquetas no código
//
// Um atributo é uma etiqueta presa a uma parte do código. Sozinho, ele não faz
// nada: alguém precisa lê-lo.
//
// A tela deveria mostrar o rótulo de cada propriedade, quando houver um. Está
// mostrando sempre o nome.

using System.Reflection;

var rotulos = typeof(Cliente).GetProperties().Select(RotuloDe);

Teste.MesmosItens(rotulos, ["Nome completo", "Cidade"]);

static string RotuloDe(PropertyInfo propriedade)
{
    return propriedade.GetCustomAttribute<RotuloAttribute>()?.Texto ?? propriedade.Name;
}

class Cliente
{
    [Rotulo("Nome completo")]
    public string Nome { get; set; } = "";

    public string Cidade { get; set; } = "";
}

class RotuloAttribute(string texto) : Attribute
{
    public string Texto => texto;
}
