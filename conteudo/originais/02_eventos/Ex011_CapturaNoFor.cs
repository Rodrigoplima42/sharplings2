// Exercício 11: Todas as funções iguais
//
// O laço cria três funções, que deveriam devolver 0, 1 e 2. Todas devolvem 3.
//
// As três levaram a mesma variável i, e ela já tinha chegado a 3 quando foram
// chamadas.

List<Func<int>> funcoes = [];

for (int i = 0; i < 3; i++)
{
    funcoes.Add(() => i); // TODO: guarde o valor desta volta
}

Teste.MesmosItens(funcoes.Select(f => f()), [0, 1, 2]);
