using System.Collections.Concurrent;

namespace Sharplings2;

/// <summary>
/// Lê teclas uma a uma, sem esperar o Enter. Com a entrada redirecionada, cai para o modo linha:
/// a tecla vale depois do Enter.
/// </summary>
sealed class Terminal
{
    public const char Fim = '\uffff';
    public const char Esc = '\x1b';
    public const char Enter = '\n';

    private static readonly bool ComCor =
        !Console.IsOutputRedirected && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("NO_COLOR"));

    private readonly BlockingCollection<char> teclas = [];

    public Terminal()
    {
        // Em uma thread própria, o terminal fica o tempo todo em leitura e não ecoa o que é digitado.
        new Thread(LerTeclas) { IsBackground = true }.Start();
    }

    public bool TeclaDireta { get; } = !Console.IsInputRedirected;

    /// <summary>A próxima tecla, ou null se nada foi apertado nesse tempo.</summary>
    public char? Tecla(int milissegundos) => teclas.TryTake(out char tecla, milissegundos) ? tecla : null;

    public char Tecla()
    {
        char tecla = teclas.Take();
        if (tecla == Fim) teclas.Add(Fim); // quem chamou volta ao menu, que também precisa saber do fim
        return tecla;
    }

    public void Limpar()
    {
        if (!Console.IsOutputRedirected) Console.Write("\x1b[H\x1b[2J\x1b[3J");
    }

    private void LerTeclas()
    {
        while (true)
        {
            int lida = TeclaDireta ? Console.ReadKey(intercept: true).KeyChar : Console.Read();
            if (lida == -1) break;
            if (lida == '\r') lida = Enter;
            if (lida != 0) teclas.Add((char)lida); // setas e afins chegam como 0 e não valem como comandos
        }
        teclas.Add(Fim);
    }

    public static string Verde(string s) => Cor("32", s);
    public static string Vermelho(string s) => Cor("31", s);
    public static string Amarelo(string s) => Cor("33", s);
    public static string Magenta(string s) => Cor("35", s);
    public static string Ciano(string s) => Cor("36", s);
    public static string Negrito(string s) => Cor("1", s);
    public static string Apagado(string s) => Cor("2", s);

    private static string Cor(string codigo, string s) => ComCor ? $"\x1b[{codigo}m{s}\x1b[0m" : s;
}
