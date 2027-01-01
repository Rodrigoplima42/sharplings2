namespace Sharplings2;

/// <summary>
/// Um exercício do curso. O original, a solução, as dicas e a teoria ficam em conteudo/ e nunca
/// mudam; o aluno edita a cópia que está em exercicios/.
/// </summary>
sealed record Exercicio(string Raiz, string Topico, string Nome)
{
    /// <summary>Ex040_Sobrecarga -> 40</summary>
    public int Numero => int.Parse(Nome[2..5]);

    /// <summary>A primeira linha do arquivo é sempre "// Exercício 40: Título".</summary>
    public string Titulo => File.ReadLines(Original).First().Split(':', 2)[1].Trim();

    public string Arquivo => Path.Combine(Raiz, "exercicios", Topico, Nome + ".cs");

    public string Original => Path.Combine(Raiz, "conteudo", "originais", Topico, Nome + ".cs");

    public string Solucao => Path.Combine(Raiz, "conteudo", "solucoes", Topico, Nome + ".cs");

    /// <summary>Dicas da mais leve para a mais direta, separadas por uma linha com "~".</summary>
    public string[] Dicas()
    {
        string texto = File.ReadAllText(Path.Combine(Raiz, "conteudo", "dicas", Topico, Nome + ".txt"));
        return texto.ReplaceLineEndings("\n").Split("\n~\n", StringSplitOptions.TrimEntries);
    }

    /// <summary>As linhas do texto sobre o que está por trás do exercício: a primeira é o título. Vazio se não houver.</summary>
    public string[] Teoria()
    {
        string arquivo = Path.Combine(Raiz, "conteudo", "teoria", Topico, Nome + ".txt");
        return File.Exists(arquivo) ? File.ReadAllLines(arquivo) : [];
    }

    /// <summary>O que o programa recebe como se fosse digitado, ou null se não lê nada.</summary>
    public string? Entrada() => BlocoDoCabecalho("// Entrada do programa:");

    /// <summary>Fica nos comentários do cabeçalho, para o aluno também poder ver.</summary>
    public string? SaidaEsperada() => BlocoDoCabecalho("// Saída esperada:");

    private string? BlocoDoCabecalho(string marca)
    {
        const string prefixo = "//   ";
        var depoisDaMarca = File.ReadLines(Original).SkipWhile(linha => linha != marca).ToList();
        if (depoisDaMarca.Count == 0) return null;
        return string.Concat(depoisDaMarca.Skip(1)
            .TakeWhile(linha => linha.StartsWith(prefixo))
            .Select(linha => linha[prefixo.Length..] + "\n"));
    }
}
