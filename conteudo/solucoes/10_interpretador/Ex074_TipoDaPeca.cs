// Exercício 74: Projeto: que peça é esta?
//
// Cada peça tem um tipo, e o resto do interpretador depende disso. As palavras
// da linguagem, como mostre, estão sendo tomadas por nomes de variáveis.

Teste.Igual(Classificar("42"), new Peca(Tipo.Numero, "42"));
Teste.Igual(Classificar("total"), new Peca(Tipo.Nome, "total"));
Teste.Igual(Classificar("+"), new Peca(Tipo.Simbolo, "+"));
Teste.Igual(Classificar("mostre"), new Peca(Tipo.Palavra, "mostre"));
Teste.Igual(Classificar("fim"), new Peca(Tipo.Palavra, "fim"));

static Peca Classificar(string texto) => texto switch
{
    "mostre" or "se" or "enquanto" or "fim" => new Peca(Tipo.Palavra, texto),
    [>= '0' and <= '9', ..] => new Peca(Tipo.Numero, texto),
    [var primeira, ..] when char.IsLetter(primeira) => new Peca(Tipo.Nome, texto),
    _ => new Peca(Tipo.Simbolo, texto),
};

enum Tipo { Numero, Nome, Palavra, Simbolo }

record Peca(Tipo Tipo, string Texto);
