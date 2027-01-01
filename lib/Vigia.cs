using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

/// <summary>
/// Compilado junto com cada exercício. Quando uma exceção derruba o programa, anota qual foi e em
/// que linha, para o sharplings2 mostrar isso no lugar da pilha de chamadas em inglês.
/// </summary>
static class Vigia
{
    [ModuleInitializer]
    internal static void Ligar()
    {
        string? registro = Environment.GetEnvironmentVariable("SHARPLINGS2_QUEDA");
        if (registro == null) return;

        // Um estouro de pilha aborta o processo; sem isto, o sistema guardaria a memória dele em disco.
        const int PR_SET_DUMPABLE = 4;
        if (OperatingSystem.IsLinux()) prctl(PR_SET_DUMPABLE, 0, 0, 0, 0);

        AppDomain.CurrentDomain.UnhandledException += (_, evento) =>
        {
            var excecao = (Exception)evento.ExceptionObject;
            File.WriteAllLines(registro, [excecao.GetType().Name, Linha(excecao).ToString(), excecao.Message]);
            Environment.Exit(1);
        };
    }

    /// <summary>A linha do exercício mais próxima do erro, ou 0 se não houver.</summary>
    private static int Linha(Exception excecao) => new StackTrace(excecao, true).GetFrames()
        .Where(f => Path.GetFileName(f.GetFileName() ?? "").StartsWith("Ex"))
        .Select(f => f.GetFileLineNumber())
        .FirstOrDefault();

    [DllImport("libc")]
    private static extern int prctl(int opcao, nuint a, nuint b, nuint c, nuint d);
}
