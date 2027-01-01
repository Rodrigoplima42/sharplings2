// Exercício 80: Projeto final: a Barbatana completa
//
// As peças estão juntas: o texto é separado, vira uma árvore e roda. Seu último
// trabalho é ensinar um comando novo, que repete o corpo um número de vezes:
//
//   repita 3
//     mostre 7
//   fim
//
// São dois passos, e o Repita já foi declarado no fim do arquivo:
//   1. no Leitor, entender o comando
//   2. na Barbatana, executá-lo

using System.Text.RegularExpressions;

var fatorial = Barbatana.Rodar("""
    total = 1
    n = 1
    repita 5
        total = total * n
        n = n + 1
    fim
    mostre total
    se total > 100
        mostre n - 1
    fim
    """);
Teste.MesmosItens(fatorial, ["120", "5"]);

var fibonacci = Barbatana.Rodar("""
    a = 0  b = 1
    enquanto a < 20
        mostre a
        soma = a + b  a = b  b = soma
    fim
    """);
Teste.MesmosItens(fibonacci, ["0", "1", "1", "2", "3", "5", "8", "13"]);

class Barbatana
{
    private readonly Dictionary<string, int> memoria = [];
    private readonly List<string> saida = [];

    public static List<string> Rodar(string codigo)
    {
        var barbatana = new Barbatana();
        try
        {
            new Leitor(codigo).Programa().ForEach(barbatana.Executar);
        }
        catch (ErroNoPrograma e)
        {
            barbatana.saida.Add($"erro: {e.Message}");
        }
        return barbatana.saida;
    }

    private void Executar(Comando comando)
    {
        switch (comando)
        {
            case Mostrar(var valor):
                saida.Add(Calcular(valor).ToString());
                break;
            case Guardar(var nome, var valor):
                memoria[nome] = Calcular(valor);
                break;
            case Se(var condicao, var corpo):
                if (Calcular(condicao) != 0) corpo.ForEach(Executar);
                break;
            case Enquanto(var condicao, var corpo):
                while (Calcular(condicao) != 0) corpo.ForEach(Executar);
                break;
            case Repita(var vezes, var corpo):
                int quantas = Calcular(vezes);
                for (int i = 0; i < quantas; i++) corpo.ForEach(Executar);
                break;
            default:
                throw new ErroNoPrograma($"não sei executar {comando.GetType().Name}");
        }
    }

    private int Calcular(Expressao e) => e switch
    {
        Numero(var valor) => valor,
        Nome(var nome) => memoria.TryGetValue(nome, out int valor)
            ? valor
            : throw new ErroNoPrograma($"não conheço {nome}"),
        Conta(var a, var sinal, var b) => (sinal, Calcular(a), Calcular(b)) switch
        {
            ("+", var x, var y) => x + y,
            ("-", var x, var y) => x - y,
            ("*", var x, var y) => x * y,
            (">", var x, var y) => x > y ? 1 : 0,
            ("<", var x, var y) => x < y ? 1 : 0,
            _ => throw new ErroNoPrograma($"não conheço o sinal {sinal}"),
        },
        _ => throw new ErroNoPrograma($"não sei calcular {e}"),
    };
}

class Leitor(string codigo)
{
    // Números, nomes ou um símbolo sozinho.
    private readonly string[] pecas =
        Regex.Matches(codigo, @"\d+|\p{L}+|\S").Select(m => m.Value).ToArray();
    private int posicao;

    private string Atual => posicao < pecas.Length ? pecas[posicao] : "";

    private string Avancar() => posicao < pecas.Length
        ? pecas[posicao++]
        : throw new ErroNoPrograma("o programa acabou cedo demais");

    public List<Comando> Programa()
    {
        List<Comando> comandos = [];
        while (Atual != "") comandos.Add(LerComando());
        return comandos;
    }

    private List<Comando> Bloco()
    {
        List<Comando> comandos = [];
        while (Atual != "fim") comandos.Add(LerComando());
        Avancar(); // o fim
        return comandos;
    }

    private Comando LerComando()
    {
        string peca = Avancar();
        switch (peca)
        {
            case "mostre":
                return new Mostrar(Comparacao());
            case "se":
                return new Se(Comparacao(), Bloco());
            case "enquanto":
                return new Enquanto(Comparacao(), Bloco());
            case "repita":
                return new Repita(Comparacao(), Bloco());
        }
        if (Atual != "=") throw new ErroNoPrograma($"não entendi \"{peca}\"");
        Avancar(); // o =
        return new Guardar(peca, Comparacao());
    }

    private Expressao Comparacao() => Contas(["<", ">"], Soma);
    private Expressao Soma() => Contas(["+", "-"], Produto);
    private Expressao Produto() => Contas(["*"], Valor);

    // Os três níveis têm a mesma forma: só mudam os sinais e o nível de baixo.
    private Expressao Contas(string[] sinais, Func<Expressao> nivelDeBaixo)
    {
        var esquerda = nivelDeBaixo();
        while (sinais.Contains(Atual)) esquerda = new Conta(esquerda, Avancar(), nivelDeBaixo());
        return esquerda;
    }

    private Expressao Valor()
    {
        string peca = Avancar();
        if (int.TryParse(peca, out int numero)) return new Numero(numero);
        if (char.IsLetter(peca[0])) return new Nome(peca);
        if (peca != "(") throw new ErroNoPrograma($"não esperava \"{peca}\"");
        var dentro = Comparacao();
        if (Avancar() != ")") throw new ErroNoPrograma("faltou fechar um parêntese");
        return dentro;
    }
}

class ErroNoPrograma(string mensagem) : Exception(mensagem);

abstract record Comando;
record Mostrar(Expressao Valor) : Comando;
record Guardar(string Nome, Expressao Valor) : Comando;
record Se(Expressao Condicao, List<Comando> Corpo) : Comando;
record Enquanto(Expressao Condicao, List<Comando> Corpo) : Comando;
record Repita(Expressao Vezes, List<Comando> Corpo) : Comando;

abstract record Expressao;
record Numero(int Valor) : Expressao;
record Nome(string Texto) : Expressao;
record Conta(Expressao Esquerda, string Sinal, Expressao Direita) : Expressao;
