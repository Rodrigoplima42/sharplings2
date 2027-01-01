// Exercício 59: A classe que cria o que usa
//
// A saudação depende da hora. A classe cria o próprio relógio, então não há
// como testá-la de manhã e de noite sem esperar o dia passar.
//
// Receba o relógio pelo construtor, e quem usa a classe escolhe qual.

Teste.Igual(new Saudacao(new RelogioParado(9)).Texto(), "Bom dia");
Teste.Igual(new Saudacao(new RelogioParado(21)).Texto(), "Boa noite");

class Saudacao // TODO: receba o relógio no construtor
{
    private readonly IRelogio relogio = new RelogioReal();

    public string Texto() => relogio.Hora < 12 ? "Bom dia" : "Boa noite";
}

interface IRelogio
{
    int Hora { get; }
}

class RelogioReal : IRelogio
{
    public int Hora => DateTime.Now.Hour;
}

class RelogioParado(int hora) : IRelogio
{
    public int Hora => hora;
}
