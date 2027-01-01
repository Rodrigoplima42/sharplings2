// Exercício 36: Ninguém consegue esperar por void
//
// Salvar trabalha de forma assíncrona, mas promete void. Quem chama não recebe
// nada em que possa usar await, e o compilador reclama.

bool salvo = false;

await Salvar();

Teste.Igual(salvo, true);

async void Salvar() // TODO: devolva algo que dê para esperar
{
    await Task.Delay(30);
    salvo = true;
}
