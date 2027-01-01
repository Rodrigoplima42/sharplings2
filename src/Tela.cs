using static Sharplings2.Terminal;

namespace Sharplings2;

/// <summary>Tudo o que é impresso na tela.</summary>
static class Tela
{
    private const int MaxErros = 3;
    private const int MaxLinhasSemFim = 8;
    private const int LarguraBarra = 30;

    public static void Cabecalho(Curso curso, Exercicio e)
    {
        int total = curso.Exercicios.Count;
        int cheio = curso.TotalFeitos * LarguraBarra / total;
        string barra = Verde(new string('█', cheio)) + Apagado(new string('░', LarguraBarra - cheio));
        Console.WriteLine($"{Negrito("SHARPLINGS 2")}  {barra}  {curso.TotalFeitos}/{total}");
        Console.WriteLine();
        Console.WriteLine(Negrito($"Exercício {e.Numero}: {e.Titulo}"));
        Console.WriteLine(Ciano(Caminho(e.Arquivo)));
        Console.WriteLine();
    }

    public static void Mostrar(Resultado resultado)
    {
        switch (resultado)
        {
            case Passou(var saida):
                ImprimirSaida(saida);
                Console.WriteLine(Verde(Negrito("✓ Passou!")));
                break;
            case NaoCompila(var erros):
                Console.WriteLine(Vermelho(Negrito("✗ Ainda não compila")));
                Console.WriteLine();
                foreach (var erro in erros.Take(MaxErros)) Problema(erro.Local, $"{erro.Mensagem} {Apagado($"({erro.Codigo})")}");
                if (erros.Count > MaxErros)
                {
                    Console.WriteLine(Apagado($"... e mais {erros.Count - MaxErros} erro(s). "
                        + "Comece pelo primeiro: os outros costumam ser consequência."));
                }
                break;
            case Falhou(var saida, var queda):
                ImprimirSaida(saida);
                if (queda == null)
                {
                    Console.WriteLine(Vermelho(Negrito("✗ Compila, mas ainda não está certo")));
                    break;
                }
                Console.WriteLine(Vermelho(Negrito("✗ Compila, mas um erro derrubou o programa")));
                Console.WriteLine();
                Problema(queda.Local, $"{queda.Excecao}: {queda.Mensagem}");
                break;
            case SaidaDiferente(var esperada, var obtida):
                ImprimirSaida(obtida);
                Console.WriteLine(Vermelho(Negrito("✗ Compila, mas a saída não é a esperada")));
                PrimeiraDiferenca(esperada, obtida);
                break;
            case NaoTerminou(var saida):
                ImprimirSaida(string.Join('\n', saida.Split('\n').Take(MaxLinhasSemFim)));
                Console.WriteLine(Vermelho(Negrito("✗ O programa não termina")));
                break;
        }
    }

    private static void Problema(Local local, string mensagem)
    {
        Console.WriteLine((local.Linha > 0 ? Vermelho($"linha {local.Linha}: ") : "") + mensagem);
        if (local.Trecho.Trim() != "")
        {
            string margem = $"{local.Linha,5} | ";
            Console.WriteLine(Apagado(margem) + local.Trecho.Replace('\t', ' '));
            if (local.Coluna > 0) Console.WriteLine(new string(' ', margem.Length + local.Coluna - 1) + Vermelho("^"));
        }
        Console.WriteLine();
    }

    private static void ImprimirSaida(string saida)
    {
        if (saida.Trim() == "") return;
        Console.WriteLine(Apagado("Saída do programa:"));
        foreach (string linha in saida.Split('\n'))
        {
            string texto = "  " + linha;
            if (linha.StartsWith('✓')) texto = Verde(texto);
            if (linha.StartsWith('✗')) texto = Vermelho(texto);
            Console.WriteLine(texto);
        }
        Console.WriteLine();
    }

    private static void PrimeiraDiferenca(string esperada, string obtida)
    {
        string[] a = esperada.Split('\n');
        string[] b = obtida == "" ? [] : obtida.Split('\n');
        for (int i = 0; i < Math.Max(a.Length, b.Length); i++)
        {
            string linhaEsperada = i < a.Length ? $"\"{a[i]}\"" : "(nada)";
            string linhaObtida = i < b.Length ? $"\"{b[i]}\"" : "(nada)";
            if (linhaEsperada == linhaObtida) continue;
            Console.WriteLine($"  A primeira diferença está na linha {i + 1} da saída:");
            Console.WriteLine($"    esperado: {linhaEsperada}");
            Console.WriteLine($"    obtido:   {linhaObtida}");
            return;
        }
    }

    /// <summary>O botão de dica: explica o erro atual e mostra as primeiras dicas do exercício.</summary>
    public static void Dicas(Exercicio e, Resultado resultado, int quantas)
    {
        Console.WriteLine();
        if (Explicador.Explicar(resultado) is string explicacao)
        {
            Console.WriteLine(Amarelo(Negrito("O que esse erro quer dizer")));
            Recuado(explicacao);
        }
        string[] dicas = e.Dicas();
        for (int i = 0; i < Math.Min(quantas, dicas.Length); i++)
        {
            Console.WriteLine(Amarelo(Negrito($"Dica {i + 1} de {dicas.Length}")));
            Recuado(dicas[i]);
        }
    }

    private static void Recuado(string texto)
    {
        foreach (string linha in texto.Split('\n')) Console.WriteLine("  " + linha);
        Console.WriteLine();
    }

    /// <summary>O botão de teoria: o que está por trás do exercício, sem entregar a resposta.</summary>
    public static void Teoria(Exercicio e)
    {
        if (e.Teoria() is not [var titulo, .. var linhas]) return;
        Console.WriteLine(Amarelo(Negrito("Teoria: " + titulo)));
        foreach (string linha in linhas)
        {
            bool codigo = linha.StartsWith("    "); // os exemplos são as linhas recuadas
            Console.WriteLine(linha == "" ? "" : "  " + (codigo ? Realce.Colorir(linha) : linha));
        }
    }

    public static void Solucao(Exercicio e) =>
        Console.WriteLine(Apagado("Compare com uma solução possível: " + Caminho(e.Solucao)));

    /// <summary>Uma linha por tópico, para caber na tela.</summary>
    public static void Mapa(Curso curso, Exercicio atual)
    {
        Console.WriteLine(Negrito($"Progresso: {curso.TotalFeitos}/{curso.Exercicios.Count}"));
        Console.WriteLine();
        foreach (var topico in curso.PorTopico)
        {
            string marcas = string.Concat(topico.Select(e => e == atual ? Amarelo("▶") : Marca(curso, e)));
            Console.WriteLine($"  {topico.Key,-18} {topico.First().Numero,3} a {topico.Last().Numero,-3}  {marcas}");
        }
        Console.WriteLine();
    }

    public static void ListaCompleta(Curso curso)
    {
        foreach (var topico in curso.PorTopico)
        {
            Console.WriteLine(Negrito(topico.Key));
            foreach (var e in topico) Console.WriteLine($"  {Marca(curso, e)} {e.Numero,3}  {e.Titulo}");
        }
        Console.WriteLine();
        Console.WriteLine($"Feitos: {curso.TotalFeitos}/{curso.Exercicios.Count}");
    }

    private static string Marca(Curso curso, Exercicio e) => curso.Feito(e) ? Verde("✓") : Apagado("·");

    public static void Fim() => Console.WriteLine(Verde(Negrito("Você terminou todos os exercícios. Parabéns!")));

    /// <summary>Relativo à pasta atual, se estiver dentro dela.</summary>
    public static string Caminho(string arquivo)
    {
        string relativo = Path.GetRelativePath(Environment.CurrentDirectory, arquivo);
        return relativo.StartsWith("..") ? arquivo : relativo;
    }
}
