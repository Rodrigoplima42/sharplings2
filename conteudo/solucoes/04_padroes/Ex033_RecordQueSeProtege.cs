// Exercício 33: Uma idade impossível
//
// Um record não precisa aceitar qualquer valor. Dá para declarar a propriedade
// por extenso e conferir o que chegou. Falta a conferência.

Teste.Igual(new Idade(30).Anos, 30);
Teste.Lanca<ArgumentException>(() => new Idade(-5));

record Idade(int Anos)
{
    public int Anos { get; } = Anos >= 0 ? Anos : throw new ArgumentException("Idade negativa");
}
