// Exercício 63: Todos com o mesmo
//
// O contador de visitas deveria ser um só para o programa inteiro. O container
// cria um novo a cada pedido, e a contagem recomeça do zero.
//
// Guarde o objeto na primeira vez e devolva o mesmo nas seguintes.

var container = new Container(() => new Contador());

container.Resolver().Visitas++;
container.Resolver().Visitas++;

Teste.Igual(container.Resolver().Visitas, 2);

class Container(Func<Contador> receita)
{
    private Contador? guardado;

    public Contador Resolver()
    {
        guardado = receita(); // TODO: só crie se ainda não houver um
        return guardado;
    }
}

class Contador
{
    public int Visitas { get; set; }
}
