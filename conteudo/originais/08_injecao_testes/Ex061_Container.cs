// Exercício 61: O caderno de quem faz o quê
//
// Um container guarda a informação "quando pedirem esta interface, crie esta
// classe". Registrar está anotando na página errada, e Resolver não acha nada.

var container = new Container();
container.Registrar<IMotor, MotorEletrico>();

Teste.Igual(container.Resolver<IMotor>().Ligar(), "zzz");

class Container
{
    private readonly Dictionary<Type, Func<object>> receitas = [];

    public void Registrar<TInterface, TClasse>() where TClasse : TInterface, new()
    {
        receitas[typeof(TClasse)] = () => new TClasse(); // TODO: anote sob o que será pedido
    }

    public T Resolver<T>() => (T)receitas[typeof(T)]();
}

interface IMotor
{
    string Ligar();
}

class MotorEletrico : IMotor
{
    public string Ligar() => "zzz";
}
