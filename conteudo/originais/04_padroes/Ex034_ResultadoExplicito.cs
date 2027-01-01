// Exercício 34: Quando dá errado sem ser exceção
//
// Falta de saldo é algo esperado, e não um defeito do programa. Sacar devolve
// um Resultado, que é Sucesso ou Falha, e quem chama trata os dois.
//
// Mas o método diz que deu certo até quando não dá.

Teste.Igual(Descrever(Sacar(100, 30)), "Restam 70");
Teste.Igual(Descrever(Sacar(100, 500)), "Não deu: saldo insuficiente");

static Resultado Sacar(int saldo, int valor)
{
    if (valor > saldo) return new Sucesso(saldo); // TODO: devolva a falha com o motivo
    return new Sucesso(saldo - valor);
}

static string Descrever(Resultado resultado) => resultado switch
{
    Sucesso(var saldo) => $"Restam {saldo}",
    Falha(var motivo) => $"Não deu: {motivo}",
    _ => throw new InvalidOperationException("resultado desconhecido"),
};

abstract record Resultado;
record Sucesso(int Saldo) : Resultado;
record Falha(string Motivo) : Resultado;
