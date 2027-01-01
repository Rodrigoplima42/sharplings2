// Exercício 66: Esperar a outra thread
//
// Uma thread é uma segunda linha de trabalho, que anda ao mesmo tempo que o
// programa principal. O programa lê o resultado sem esperar que ela termine.

int resultado = 0;

var ajudante = new Thread(() =>
{
    Thread.Sleep(200); // finge uma conta demorada
    resultado = 42;
});
ajudante.Start();
// TODO: espere a ajudante terminar

Teste.Igual(resultado, 42);
