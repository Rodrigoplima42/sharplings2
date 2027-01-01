// Exercício 28: A letra que sempre serve
//
// EhLetra deveria aceitar só letras de a até z. Aceita qualquer coisa, até o
// ponto de interrogação.
//
// Dá para juntar padrões com and, or e not.

Teste.Igual(EhLetra('m'), true);
Teste.Igual(EhLetra('?'), false);
Teste.Igual(EhLetra('7'), false);

static bool EhLetra(char c) => c is >= 'a' or <= 'z'; // TODO: as duas condições juntas
