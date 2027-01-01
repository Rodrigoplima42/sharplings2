namespace Sharplings2;

/// <summary>Para quem mexe no conteúdo: confere se todo original falha, toda solução passa e há dicas e teoria.</summary>
static class Validador
{
    private const int MinimoDicas = 2;

    public static bool Validar(IReadOnlyList<Exercicio> exercicios, Executor executor)
    {
        var problemas = exercicios
            .AsParallel().AsOrdered().WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .SelectMany(e => Problemas(e, executor).Select(p => $"✗ {e.Nome}: {p}"))
            .ToList();
        problemas.ForEach(Console.WriteLine);
        Console.WriteLine($"{exercicios.Count} exercícios conferidos, {problemas.Count} problema(s).");
        return problemas.Count == 0;
    }

    private static IEnumerable<string> Problemas(Exercicio e, Executor executor)
    {
        var original = executor.Avaliar(e, e.Original);
        if (original is Passou) yield return "o original já passa sem o aluno fazer nada";
        if (original is NaoCompila or Falhou { Queda: not null } && Explicador.Explicar(original) == null)
        {
            yield return "falta explicar: " + Resumir(original);
        }
        if (original is NaoCompila { Erros: [{ Local.Linha: 0 }, ..] })
        {
            yield return "o erro não aponta uma linha: " + Resumir(original);
        }
        var solucao = executor.Avaliar(e, e.Solucao);
        if (solucao is not Passou) yield return "a solução não passa: " + Resumir(solucao);
        if (e.Dicas().Length < MinimoDicas) yield return $"tem menos de {MinimoDicas} dicas";
        if (e.Teoria().Length == 0) yield return "falta a teoria";
    }

    /// <summary>Em uma linha só, o motivo de o exercício não ter passado.</summary>
    private static string Resumir(Resultado resultado) => resultado switch
    {
        NaoCompila(var erros) => $"linha {erros[0].Local.Linha}: {erros[0].Codigo} {erros[0].Mensagem}",
        Falhou(_, Queda queda) => $"linha {queda.Local.Linha}: {queda.Excecao}: {queda.Mensagem}",
        Falhou(var saida, _) => saida.ReplaceLineEndings(" "),
        SaidaDiferente(_, var obtida) => "saída diferente: " + obtida.ReplaceLineEndings(" "),
        NaoTerminou => "não termina",
        _ => "passou",
    };
}
