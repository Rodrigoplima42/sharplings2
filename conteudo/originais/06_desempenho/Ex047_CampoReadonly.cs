// Exercício 47: O contador que não conta
//
// O contador é um struct guardado em um campo readonly. Para proteger o campo,
// o C# chama Somar em uma cópia escondida, e o original nunca muda.
//
// Não há erro nem aviso: só a conta errada.

var catraca = new Catraca();
catraca.Passar();
catraca.Passar();

Teste.Igual(catraca.Total, 2);

class Catraca
{
    private readonly Contador contador; // TODO: permita que o campo mude

    public void Passar() => contador.Somar();
    public int Total => contador.Valor;
}

struct Contador
{
    public int Valor { get; private set; }

    public void Somar() => Valor++;
}
