// Exercício 73: Projeto: separar o código em peças
//
// Daqui até o fim, você vai montar o interpretador da Barbatana, uma linguagem
// bem pequena. O primeiro passo é cortar o texto em peças: números, nomes e
// símbolos.
//
// O separador corta os números no meio: 120 vira 1, 2 e 0.

Teste.MesmosItens(Separar("x = 120 + 7"), ["x", "=", "120", "+", "7"]);
Teste.MesmosItens(Separar("total*(35-x)"), ["total", "*", "(", "35", "-", "x", ")"]);

static List<string> Separar(string codigo)
{
    List<string> pecas = [];
    int i = 0;
    while (i < codigo.Length)
    {
        int inicio = i;
        if (char.IsWhiteSpace(codigo[i]))
        {
            i++;
            continue;
        }
        if (char.IsLetter(codigo[i]))
        {
            while (i < codigo.Length && char.IsLetter(codigo[i])) i++;
        }
        else if (char.IsDigit(codigo[i]))
        {
            i++; // TODO: ande até o fim do número, como é feito com as letras
        }
        else
        {
            i++; // um símbolo tem um caractere só
        }
        pecas.Add(codigo[inicio..i]);
    }
    return pecas;
}
