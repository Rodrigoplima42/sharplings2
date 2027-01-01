// Exercício 29: O caso geral por último
//
// O switch calcula a área de cada forma. O primeiro caso serve para qualquer
// Forma, e os que vêm depois nunca teriam vez. O compilador percebeu.

Teste.Igual(Area(new Quadrado(3)), 9.0);
Teste.Igual(Area(new Retangulo(2, 5)), 10.0);
Teste.Igual(Area(new Ponto()), 0.0);

static double Area(Forma forma) => forma switch
{
    Forma => 0, // TODO: deixe este caso por último
    Quadrado q => q.Lado * q.Lado,
    Retangulo r => r.Largura * r.Altura,
};

abstract record Forma;
record Ponto : Forma;
record Quadrado(double Lado) : Forma;
record Retangulo(double Largura, double Altura) : Forma;
