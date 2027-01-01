// Exercício 58: De textos para um objeto
//
// Os dados de um formulário chegam sempre como texto. Preencher cria o objeto
// e põe cada valor na propriedade de mesmo nome, mas não consegue pôr um texto
// em uma propriedade int.

var dados = new Dictionary<string, string> { ["Nome"] = "Lia", ["Idade"] = "31" };

var pessoa = Preencher<Pessoa>(dados);

Teste.Igual(pessoa.Nome, "Lia");
Teste.Igual(pessoa.Idade, 31);

static T Preencher<T>(Dictionary<string, string> dados) where T : new()
{
    var objeto = new T();
    foreach (var propriedade in typeof(T).GetProperties())
    {
        string texto = dados[propriedade.Name];
        propriedade.SetValue(objeto, Convert.ChangeType(texto, propriedade.PropertyType));
    }
    return objeto;
}

class Pessoa
{
    public string Nome { get; set; } = "";
    public int Idade { get; set; }
}
