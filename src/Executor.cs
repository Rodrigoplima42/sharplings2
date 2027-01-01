using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis.Text;

namespace Sharplings2;

/// <summary>Compila um exercício e o roda em outro processo, para que nada nele derrube o sharplings2.</summary>
sealed partial class Executor
{
    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(10);
    private const int LimiteCaracteres = 50_000;
    private const string LimiteMemoria = "0x10000000"; // 256 MB

    /// <summary>Os mesmos que o .NET põe sozinho em um projeto novo.</summary>
    private const string UsingsImplicitos = """
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        """;

    private static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-BR");

    private readonly string temporario = Directory.CreateTempSubdirectory("sharplings2-").FullName;
    private readonly SyntaxTree[] apoio;
    private readonly MetadataReference[] referencias;
    private readonly CSharpCompilationOptions opcoes;

    public Executor(string raiz)
    {
        apoio = [
            CSharpSyntaxTree.ParseText(UsingsImplicitos, encoding: Encoding.UTF8),
            .. Directory.GetFiles(Path.Combine(raiz, "lib"), "*.cs").Select(Ler),
        ];

        string runtime = RuntimeEnvironment.GetRuntimeDirectory();
        referencias = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Where(dll => dll.StartsWith(runtime))
            .Select(dll => (MetadataReference)MetadataReference.CreateFromFile(dll))
            .ToArray();

        var reprovam = XDocument.Load(Path.Combine(raiz, "Directory.Build.props"))
            .Descendants("WarningsAsErrors").Single().Value
            .Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        opcoes = new CSharpCompilationOptions(OutputKind.ConsoleApplication,
            nullableContextOptions: NullableContextOptions.Enable,
            specificDiagnosticOptions: reprovam.Select(c => KeyValuePair.Create(c, ReportDiagnostic.Error)));

        // No encerramento, e não em um Dispose, para limpar também depois de um Ctrl+C.
        AppDomain.CurrentDomain.ProcessExit += (_, _) => Directory.Delete(temporario, recursive: true);
    }

    public Resultado Avaliar(Exercicio exercicio, string fonte)
    {
        string pasta = Path.Combine(temporario, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(pasta);
        string dll = Path.Combine(pasta, "exercicio.dll");

        var arvore = Ler(fonte);
        var erros = Compilar(arvore, dll);
        return erros.Count > 0 ? new NaoCompila(erros) : Rodar(exercicio, arvore.GetText(), dll);
    }

    private static SyntaxTree Ler(string arquivo) =>
        CSharpSyntaxTree.ParseText(SourceText.From(File.ReadAllText(arquivo), Encoding.UTF8), path: arquivo);

    private List<Erro> Compilar(SyntaxTree exercicio, string dll)
    {
        // Com a sintaxe quebrada, os outros erros são só consequência: o dotnet também para aqui.
        var diagnosticos = exercicio.GetDiagnostics().Where(EhErro).ToList();
        if (diagnosticos.Count == 0)
        {
            var compilacao = CSharpCompilation.Create("exercicio", [exercicio, .. apoio], referencias, opcoes);
            using var codigo = File.Create(dll);
            using var simbolos = File.Create(Path.ChangeExtension(dll, ".pdb"));
            diagnosticos = compilacao
                .Emit(codigo, simbolos, options: new EmitOptions(debugInformationFormat: DebugInformationFormat.PortablePdb))
                .Diagnostics.Where(EhErro).ToList();
        }
        return diagnosticos
            .OrderBy(d => d.DefaultSeverity != DiagnosticSeverity.Error) // os avisos que reprovam vêm depois
            .ThenBy(d => d.Location.SourceSpan.Start)
            .Select(d => Converter(d, exercicio))
            .ToList();
    }

    private static bool EhErro(Diagnostic d) => d.Severity == DiagnosticSeverity.Error;

    private static Erro Converter(Diagnostic d, SyntaxTree exercicio)
    {
        var inicio = d.Location.GetLineSpan().StartLinePosition;
        var local = d.Location.SourceTree == exercicio
            ? LocalEm(exercicio.GetText(), inicio.Line + 1, inicio.Character + 1)
            : new Local(0, 0, "");
        return new Erro(d.Id, NamespacesComuns().Replace(d.GetMessage(Portugues), ""), local);
    }

    private static Local LocalEm(SourceText texto, int linha, int coluna) =>
        linha >= 1 && linha <= texto.Lines.Count
            ? new Local(linha, coluna, texto.Lines[linha - 1].ToString())
            : new Local(0, 0, "");

    /// <summary>System.Collections.Generic.List -> List</summary>
    [GeneratedRegex(@"\bSystem\.(?:Collections\.Generic\.|Linq\.|Text\.|IO\.|Threading\.Tasks\.)?(?=[A-Z])")]
    private static partial Regex NamespacesComuns();

    private Resultado Rodar(Exercicio exercicio, SourceText fonte, string dll)
    {
        string registroQueda = Path.ChangeExtension(dll, ".queda");
        var inicio = new ProcessStartInfo(Environment.ProcessPath!)
        {
            ArgumentList =
            {
                "exec", "--runtimeconfig", Path.Combine(AppContext.BaseDirectory, "Sharplings2.runtimeconfig.json"), dll,
            },
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        inicio.Environment["SHARPLINGS2_QUEDA"] = registroQueda;
        inicio.Environment["DOTNET_GCHeapHardLimit"] = LimiteMemoria;
        // O mesmo idioma em qualquer computador: ele decide, por exemplo, se 2.5 aparece como 2,5.
        inicio.Environment["LC_ALL"] = "pt_BR.UTF-8";
        inicio.Environment.Remove("DOTNET_SYSTEM_GLOBALIZATION_INVARIANT");

        using var processo = Process.Start(inicio)!;
        var leituraSaida = Task.Run(() => LerSaida(processo, processo.StandardOutput));
        var leituraErros = Task.Run(() => LerSaida(processo, processo.StandardError));
        Digitar(processo, exercicio.Entrada());

        bool terminou = processo.WaitForExit(Limite);
        if (!terminou) processo.Kill(entireProcessTree: true);
        string saida = leituraSaida.Result;
        string erros = leituraErros.Result;
        processo.WaitForExit();

        if (File.Exists(registroQueda))
        {
            string[] registro = File.ReadAllLines(registroQueda);
            var local = LocalEm(fonte, int.Parse(registro[1]), 0);
            return new Falhou(Normalizar(saida), new Queda(registro[0], string.Join(' ', registro[2..]), local));
        }
        if (erros.StartsWith("Stack overflow"))
        {
            // Aqui o .NET aborta sem avisar o Vigia, e o que imprime são milhares de linhas de pilha.
            return new Falhou(Normalizar(saida), new Queda("StackOverflowException", "Stack overflow.", new Local(0, 0, "")));
        }
        if (!terminou || saida.Length > LimiteCaracteres) return new NaoTerminou(saida);

        saida = Normalizar(saida + erros);
        if (processo.ExitCode != 0) return new Falhou(saida, null);

        string esperada = Normalizar(exercicio.SaidaEsperada() ?? saida);
        return saida == esperada ? new Passou(saida) : new SaidaDiferente(esperada, saida);
    }

    private static void Digitar(Process processo, string? entrada)
    {
        try
        {
            processo.StandardInput.Write(entrada);
            processo.StandardInput.Close();
        }
        catch (IOException)
        {
            // O programa terminou sem ler o que tinha para ler, e tudo bem.
        }
    }

    private static string LerSaida(Process processo, StreamReader leitor)
    {
        var destino = new StringBuilder();
        var pedaco = new char[4096];
        int lidos;
        while ((lidos = leitor.Read(pedaco)) > 0)
        {
            destino.Append(pedaco, 0, lidos);
            if (destino.Length > LimiteCaracteres)
            {
                processo.Kill(entireProcessTree: true);
                break;
            }
        }
        return destino.ToString();
    }

    /// <summary>Ignora espaços no fim das linhas e linhas em branco no fim do texto.</summary>
    private static string Normalizar(string texto) =>
        string.Join('\n', texto.ReplaceLineEndings("\n").Split('\n').Select(linha => linha.TrimEnd())).TrimEnd();
}
