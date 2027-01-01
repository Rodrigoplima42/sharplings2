// Exercício 57: Chamando um método pelo nome
//
// O nome do método chega em um texto. O programa acha o método, mas o chama sem
// dizer em qual calculadora.

using System.Reflection;

var calculadora = new Calculadora(10);

Teste.Igual(Chamar(calculadora, "Somar", 5), 15);
Teste.Igual(Chamar(calculadora, "Tirar", 3), 7);

static object? Chamar(object alvo, string nome, int argumento)
{
    MethodInfo metodo = alvo.GetType().GetMethod(nome)!;
    return metodo.Invoke(null, [argumento]); // TODO: diga em qual objeto
}

class Calculadora(int inicial)
{
    public int Somar(int n) => inicial + n;
    public int Tirar(int n) => inicial - n;
}
