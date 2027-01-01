// Exercício 49: Ler um pedaço sem copiar
//
// Ano lê os quatro primeiros dígitos de uma data. O Substring cria um texto
// novo na memória só para ser lido uma vez e jogado fora.
//
// Um Span é uma janela para um pedaço do que já existe.

int ano = 0;

Teste.NaoAloca(() => ano = Ano("2026-12-31"));
Teste.Igual(ano, 2026);

static int Ano(string data)
{
    return int.Parse(data.Substring(0, 4)); // TODO: use uma janela, sem criar outro texto
}
