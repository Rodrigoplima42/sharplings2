// Exercício 7: Uma caixa de gatos é uma caixa de animais?
//
// Todo gato é um animal. Mesmo assim, o compilador não aceita uma caixa de
// gatos onde se espera uma caixa de animais.
//
// Neste caso seria seguro: da caixa só se tira. A interface precisa prometer
// isso, marcando o T com out.

ICaixa<Animal> caixa = new Caixa<Gato>(new Gato());

Teste.Igual(caixa.Abrir().Som(), "miau");

interface ICaixa<T> // TODO: prometa que T só sai
{
    T Abrir();
}

class Caixa<T>(T conteudo) : ICaixa<T>
{
    public T Abrir() => conteudo;
}

abstract class Animal
{
    public abstract string Som();
}

class Gato : Animal
{
    public override string Som() => "miau";
}
