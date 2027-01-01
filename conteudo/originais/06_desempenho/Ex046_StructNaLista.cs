// Exercício 46: A cópia que veio da lista
//
// O programa quer mover o primeiro ponto para x = 5. Mas Ponto é um struct: a
// lista entrega uma cópia, e mudar a cópia não mudaria a lista.
//
// Faça um ponto novo e guarde-o no lugar do antigo.

List<Ponto> pontos = [new(1, 2), new(3, 4)];

pontos[0].X = 5; // TODO: guarde um ponto novo nessa posição

Teste.Igual(pontos[0], new Ponto(5, 2));

record struct Ponto(int X, int Y);
