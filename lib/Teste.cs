using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;

/// <summary>Verificações usadas pelos exercícios. A primeira que falha encerra o programa.</summary>
static class Teste
{
    // O CallerArgumentExpression entrega o texto do argumento como está escrito no exercício:
    // Teste.Igual(Dobro(4), 8) se descreve sozinho como "Dobro(4)".

    /// <summary>Passa se o valor obtido for igual ao esperado.</summary>
    public static void Igual(object? obtido, object? esperado,
        [CallerArgumentExpression(nameof(obtido))] string descricao = "")
    {
        if (SaoIguais(obtido, esperado)) Passou(descricao);
        else Falhou(descricao, Mostrar(esperado), Mostrar(obtido));
    }

    /// <summary>Passa se as duas coleções tiverem os mesmos itens, na mesma ordem.</summary>
    public static void MesmosItens<T>(IEnumerable<T> obtidos, IEnumerable<T> esperados,
        [CallerArgumentExpression(nameof(obtidos))] string descricao = "")
    {
        if (obtidos.SequenceEqual(esperados)) Passou(descricao);
        else Falhou(descricao, Mostrar(esperados), Mostrar(obtidos));
    }

    /// <summary>Passa se a ação lançar uma exceção do tipo indicado.</summary>
    public static void Lanca<T>(Action acao,
        [CallerArgumentExpression(nameof(acao))] string descricao = "") where T : Exception
    {
        descricao = descricao.Replace("() => ", "");
        try
        {
            acao();
        }
        catch (T)
        {
            Passou($"{descricao} lança {typeof(T).Name}");
            return;
        }
        catch (Exception e)
        {
            Falhou(descricao, $"lançar {typeof(T).Name}", $"lançou {e.GetType().Name}: {e.Message}");
        }
        Falhou(descricao, $"lançar {typeof(T).Name}", "nenhuma exceção");
    }

    /// <summary>Como o Lanca, para uma ação que precisa de await.</summary>
    public static async Task LancaAsync<T>(Func<Task> acao,
        [CallerArgumentExpression(nameof(acao))] string descricao = "") where T : Exception
    {
        descricao = descricao.Replace("() => ", "");
        try
        {
            await acao();
        }
        catch (T)
        {
            Passou($"{descricao} lança {typeof(T).Name}");
            return;
        }
        catch (Exception e)
        {
            Falhou(descricao, $"lançar {typeof(T).Name}", $"lançou {e.GetType().Name}: {e.Message}");
        }
        Falhou(descricao, $"lançar {typeof(T).Name}", "nenhuma exceção");
    }

    /// <summary>Passa se a ação não criar nenhum objeto novo na memória.</summary>
    public static void NaoAloca(Action acao,
        [CallerArgumentExpression(nameof(acao))] string descricao = "")
    {
        descricao = descricao.Replace("() => ", "");
        // As primeiras vezes não contam: nelas o próprio .NET ainda está preparando o código.
        for (int i = 0; i < 3; i++) acao();
        long antes = GC.GetAllocatedBytesForCurrentThread();
        acao();
        long bytes = GC.GetAllocatedBytesForCurrentThread() - antes;
        if (bytes == 0) Passou($"{descricao} não aloca memória");
        else Falhou(descricao, "nenhum byte alocado", $"{bytes} bytes alocados");
    }

    private static bool SaoIguais(object? a, object? b)
    {
        if (!EhNumero(a) || !EhNumero(b)) return Equals(a, b);
        // Entre dois double, ignora o erro de arredondamento. Contra um decimal, não:
        // 0.1 + 0.2 em double é mesmo diferente de 0.3m.
        if (EhAproximado(a) && EhAproximado(b)) return Math.Abs(Convert.ToDouble(a) - Convert.ToDouble(b)) < 1e-9;
        if (EhAproximado(a) || EhAproximado(b)) return Convert.ToDouble(a) == Convert.ToDouble(b);
        return Convert.ToDecimal(a) == Convert.ToDecimal(b);
    }

    private static bool EhNumero(object? valor) => EhAproximado(valor)
        || valor is int or long or decimal or uint or ulong or short or ushort or byte or sbyte;

    private static bool EhAproximado(object? valor) => valor is double or float;

    /// <summary>O valor como seria escrito em C#, e não como o Console o mostraria.</summary>
    private static string Mostrar(object? valor) => valor switch
    {
        null => "null",
        string s => '"' + s.Replace("\n", "\\n") + '"',
        char c => $"'{c}'",
        bool b => b ? "true" : "false",
        IFormattable f when EhNumero(valor) => f.ToString(null, CultureInfo.InvariantCulture),
        IEnumerable itens => "[" + string.Join(", ", itens.Cast<object?>().Select(Mostrar)) + "]",
        _ => valor.ToString() ?? "null",
    };

    private static void Passou(string descricao) => Console.WriteLine("✓ " + descricao);

    private static void Falhou(string descricao, string esperado, string obtido)
    {
        Console.WriteLine("✗ " + descricao);
        Console.WriteLine("    esperado: " + esperado);
        Console.WriteLine("    obtido:   " + obtido);
        Environment.Exit(1);
    }
}
