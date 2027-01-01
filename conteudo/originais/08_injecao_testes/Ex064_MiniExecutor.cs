// Exercício 64: O seu próprio xUnit
//
// O executor acha os métodos marcados com [Fato], roda cada um e anota o que
// aconteceu. Quando um teste falha, porém, o motivo não aparece: vem uma
// mensagem genérica em inglês.
//
// O Invoke embrulha a exceção. A de verdade está dentro dela.

using System.Reflection;

Teste.MesmosItens(Rodar(new TestesDeSoma()), ["Certo: ok", "Errado: esperava 5, veio 4"]);

static List<string> Rodar(object testes)
{
    List<string> relatorio = [];
    var metodos = testes.GetType().GetMethods().Where(m => m.IsDefined(typeof(FatoAttribute)));
    foreach (var metodo in metodos)
    {
        try
        {
            metodo.Invoke(testes, null);
            relatorio.Add($"{metodo.Name}: ok");
        }
        catch (TargetInvocationException e)
        {
            relatorio.Add($"{metodo.Name}: {e.Message}"); // TODO: mostre o motivo de verdade
        }
    }
    return relatorio;
}

class TestesDeSoma
{
    [Fato]
    public void Certo() => Conferir(2 + 3, 5);

    [Fato]
    public void Errado() => Conferir(2 + 2, 5);

    private static void Conferir(int obtido, int esperado)
    {
        if (obtido != esperado) throw new Exception($"esperava {esperado}, veio {obtido}");
    }
}

class FatoAttribute : Attribute;
