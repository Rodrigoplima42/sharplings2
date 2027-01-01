using System.Text.RegularExpressions;

namespace Sharplings2;

/// <summary>Colore os exemplos de código da teoria, como um editor faria.</summary>
static partial class Realce
{
    // A ordem importa: dentro de um texto ou de um comentário, nada mais é colorido.
    // "nome" é o que começa com maiúscula: em C#, tipos, métodos e propriedades.
    [GeneratedRegex("""
        (?<texto>\$"(?:\{[^{}]*\}|\\.|[^"\\])*"|@"[^"]*"|"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])+')
        |(?<comentario>//.*)
        |(?<palavra>\b(?:abstract|and|as|async|await|base|bool|break|case|catch|char|checked|class|const
            |continue|decimal|default|do|double|else|enum|false|field|finally|float|for|foreach|get|if|in
            |init|int|interface|internal|is|long|namespace|new|not|null|object|or|out|override|private
            |protected|public|readonly|record|ref|return|sealed|set|static|string|struct|switch|this
            |throw|true|try|using|value|var|virtual|void|where|while|with)\b)
        |(?<nome>\b[A-Z]\w*)
        |(?<numero>\b\d[\d_]*(?:\.\d+)?[mLf]?\b)
        """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex Partes();

    public static string Colorir(string linha) => Partes().Replace(linha, Cor);

    private static string Cor(Match parte)
    {
        if (parte.Groups["comentario"].Success) return Terminal.Verde(parte.Value);
        if (parte.Groups["palavra"].Success) return Terminal.Magenta(parte.Value);
        if (parte.Groups["nome"].Success) return Terminal.Ciano(parte.Value);
        return Terminal.Amarelo(parte.Value);
    }
}
