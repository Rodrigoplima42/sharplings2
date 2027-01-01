// Exercício 25: Juntando tudo em um valor
//
// Aggregate percorre a sequência carregando um resultado parcial. Aqui ele
// deveria multiplicar todos os números, mas dá sempre zero.

int[] numeros = [2, 3, 7];

int produto = numeros.Aggregate(0, (parcial, n) => parcial * n); // TODO: o começo certo

Teste.Igual(produto, 42);
