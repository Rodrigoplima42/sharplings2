// Exercício 65: Um teste, vários casos
//
// O método Somar tem três etiquetas [Caso], uma para cada conta. O executor
// pede uma etiqueta só, e o .NET não sabe qual devolver.
//
// Rode o método uma vez para cada caso.

using System.Reflection;

Teste.Igual(Rodar(typeof(Contas).GetMethod("Somar")!), 3);

static int Rodar(MethodInfo metodo)
{
    int rodados = 0;
    var caso = metodo.GetCustomAttribute<CasoAttribute>()!; // TODO: percorra todos os casos
    metodo.Invoke(null, caso.Valores);
    rodados++;
    return rodados;
}

static class Contas
{
    [Caso(1, 1, 2)]
    [Caso(2, 3, 5)]
    [Caso(-4, 4, 0)]
    public static void Somar(int a, int b, int esperado)
    {
        if (a + b != esperado) throw new Exception($"{a} + {b} não deu {esperado}");
    }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
class CasoAttribute(params object[] valores) : Attribute
{
    public object[] Valores => valores;
}
