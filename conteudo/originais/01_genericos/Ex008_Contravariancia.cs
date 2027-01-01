// Exercício 8: Quem cuida de todos cuida de um
//
// O veterinário sabe tratar qualquer animal. Então deveria servir onde se
// pede alguém que trate gatos, mas o compilador não aceita.
//
// Aqui o T só entra: aparece nos parâmetros e nunca é devolvido.

ITratador<Gato> tratador = new Veterinario();

Teste.Igual(tratador.Tratar(new Gato("Mingau")), "Mingau foi tratado");

interface ITratador<T> // TODO: prometa que T só entra
{
    string Tratar(T paciente);
}

class Veterinario : ITratador<Animal>
{
    public string Tratar(Animal paciente) => $"{paciente.Nome} foi tratado";
}

class Animal(string nome)
{
    public string Nome => nome;
}

class Gato(string nome) : Animal(nome);
