// Exercício 62: Montar uma coisa que precisa de outra
//
// O Carro pede um motor no construtor. O container tenta criá-lo sem dar nada,
// e não consegue.
//
// Ele poderia olhar o construtor, descobrir o que falta e resolver cada peça
// antes.

var container = new Container();
container.Registrar<IMotor, Motor>();
container.Registrar<Carro, Carro>();

Teste.Igual(((Carro)container.Resolver(typeof(Carro))).Andar(), "vrum");

class Container
{
    private readonly Dictionary<Type, Type> registros = [];

    public void Registrar<TPedido, TClasse>() => registros[typeof(TPedido)] = typeof(TClasse);

    public object Resolver(Type pedido)
    {
        Type classe = registros[pedido];
        object[] pecas = classe.GetConstructors()[0].GetParameters()
            .Select(p => Resolver(p.ParameterType))
            .ToArray();
        return Activator.CreateInstance(classe, pecas)!;
    }
}

interface IMotor
{
    string Som { get; }
}

class Motor : IMotor
{
    public string Som => "vrum";
}

class Carro(IMotor motor)
{
    public string Andar() => motor.Som;
}
