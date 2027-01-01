// Exercício 60: Um dublê que anota
//
// O teste quer saber se o cadastro mandou a mensagem certa, sem mandar mensagem
// nenhuma. Para isso, usa um dublê no lugar do carteiro de verdade.
//
// O dublê deveria anotar o que recebe, mas não faz nada.

var espiao = new CarteiroEspiao();
var cadastro = new Cadastro(espiao);

cadastro.Registrar("Ana");

Teste.MesmosItens(espiao.Enviadas, ["Boas-vindas, Ana!"]);

class Cadastro(ICarteiro carteiro)
{
    public void Registrar(string nome) => carteiro.Enviar($"Boas-vindas, {nome}!");
}

interface ICarteiro
{
    void Enviar(string mensagem);
}

class CarteiroEspiao : ICarteiro
{
    public List<string> Enviadas { get; } = [];

    public void Enviar(string mensagem)
    {
        // TODO: anote a mensagem
    }
}
