// Exercício 77: Projeto: a memória do programa
//
// A Barbatana guarda variáveis em um dicionário. Quando o programa usa um nome
// que nunca foi criado, ela devolve 0, em silêncio, e o erro de digitação passa
// despercebido.
//
// Lance um ErroNoPrograma nesse caso.

var barbatana = new Barbatana();
barbatana.Executar(new Guardar("x", new Numero(5)));
barbatana.Executar(new Guardar("dobro", new Conta(new Nome("x"), "+", new Nome("x"))));

Teste.Igual(barbatana.Calcular(new Nome("dobro")), 10);
Teste.Lanca<ErroNoPrograma>(() => barbatana.Calcular(new Nome("dobor")));

class Barbatana
{
    private readonly Dictionary<string, int> memoria = [];

    public void Executar(Guardar comando) => memoria[comando.Nome] = Calcular(comando.Valor);

    public int Calcular(Expressao e) => e switch
    {
        Numero(var valor) => valor,
        Nome(var nome) => memoria.TryGetValue(nome, out int valor)
            ? valor
            : throw new ErroNoPrograma($"não conheço {nome}"),
        Conta(var a, "+", var b) => Calcular(a) + Calcular(b),
        _ => throw new ErroNoPrograma($"não sei calcular {e}"),
    };
}

class ErroNoPrograma(string mensagem) : Exception(mensagem);

record Guardar(string Nome, Expressao Valor);

abstract record Expressao;
record Numero(int Valor) : Expressao;
record Nome(string Texto) : Expressao;
record Conta(Expressao Esquerda, string Sinal, Expressao Direita) : Expressao;
