// Exercício 56: Etiqueta no lugar errado
//
// AttributeUsage diz onde um atributo pode ser usado. Obrigatorio foi feito
// para propriedades, mas a declaração só o permite em classes.

using System.Reflection;

var obrigatorias = typeof(Cadastro).GetProperties()
    .Where(p => p.IsDefined(typeof(ObrigatorioAttribute)))
    .Select(p => p.Name);

Teste.MesmosItens(obrigatorias, ["Email"]);

class Cadastro
{
    [Obrigatorio]
    public string Email { get; set; } = "";

    public string Telefone { get; set; } = "";
}

[AttributeUsage(AttributeTargets.Class)] // TODO: permita em propriedades
class ObrigatorioAttribute : Attribute;
