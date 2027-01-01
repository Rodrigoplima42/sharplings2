using System.Runtime.InteropServices;
using System.Text;
using Sharplings2;

const string Ajuda = """
    Uso: ./sharplings2 [comando]

      (sem comando)       modo interativo: reavalia a cada vez que você salva o arquivo
      rodar [n]           avalia um exercício uma vez
      dica [n] [quantas]  mostra a primeira dica, ou as primeiras "quantas"
      teoria [n]          explica a teoria por trás do exercício
      lista               mostra todos os exercícios e o que já foi feito
      recomecar <n>       devolve o exercício ao estado original
      validar [n...]      confere o conteúdo do curso, todo ou só estes (para quem edita os exercícios)
      ajuda               mostra este texto

    Sem o número, rodar, dica e teoria usam o primeiro exercício pendente.
    """;

Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
using var ctrlC = PosixSignalRegistration.Create(PosixSignal.SIGINT, _ => Environment.Exit(130));

string comando = args.Length == 0 ? "" : args[0];
if (comando is "ajuda" or "-h" or "--help")
{
    Console.WriteLine(Ajuda);
    return 0;
}

string raiz = Path.GetFullPath(Environment.GetEnvironmentVariable("SHARPLINGS2_RAIZ") ?? ".");
var curso = new Curso(raiz);
curso.PrepararExercicios();
var executor = new Executor(raiz);

switch (comando)
{
    case "":
    {
        // Com tudo feito, abre no último: é pelo menu que se revê um exercício ou se reseta tudo.
        var inicial = curso.PrimeiroPendente() ?? curso.Exercicios[^1];
        new ModoInterativo(curso, executor, new Terminal(), inicial).Rodar();
        return 0;
    }
    case "rodar":
    {
        if (EscolherOuPendente() is not Exercicio e) return 1;
        var resultado = executor.Avaliar(e, e.Arquivo);
        if (resultado is Passou) curso.MarcarFeito(e);
        Tela.Cabecalho(curso, e);
        Tela.Mostrar(resultado);
        if (resultado is not Passou) return 1;
        Tela.Solucao(e);
        return 0;
    }
    case "dica":
    {
        if (EscolherOuPendente() is not Exercicio e) return 1;
        int quantas = args.Length > 2 && int.TryParse(args[2], out int n) ? n : 1;
        Tela.Cabecalho(curso, e);
        Tela.Dicas(e, executor.Avaliar(e, e.Arquivo), quantas);
        return 0;
    }
    case "teoria":
    {
        if (EscolherOuPendente() is not Exercicio e) return 1;
        Tela.Cabecalho(curso, e);
        Tela.Teoria(e);
        return 0;
    }
    case "lista":
        Tela.ListaCompleta(curso);
        return 0;
    case "recomecar":
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Diga qual exercício: ./sharplings2 recomecar 12");
            return 1;
        }
        if (Escolher(args[1]) is not Exercicio e) return 1;
        curso.Recomecar(e);
        Console.WriteLine($"Pronto: {Tela.Caminho(e.Arquivo)} voltou ao original.");
        return 0;
    }
    case "validar":
    {
        var escolhidos = args.Skip(1).Select(Escolher).ToList();
        if (escolhidos.Contains(null)) return 1;
        return Validador.Validar(escolhidos.Count == 0 ? curso.Exercicios : escolhidos!, executor) ? 0 : 1;
    }
    default:
        Console.Error.WriteLine($"Não conheço o comando \"{comando}\".\n\n{Ajuda}");
        return 1;
}

Exercicio? Escolher(string pedido)
{
    var escolhido = int.TryParse(pedido, out int numero) ? curso.PorNumero(numero) : null;
    if (escolhido == null) Console.Error.WriteLine($"Não existe o exercício \"{pedido}\".");
    return escolhido;
}

// O exercício pedido no segundo argumento ou, sem ele, o primeiro pendente.
Exercicio? EscolherOuPendente()
{
    if (args.Length > 1) return Escolher(args[1]);
    var pendente = curso.PrimeiroPendente();
    if (pendente == null) Tela.Fim();
    return pendente;
}
