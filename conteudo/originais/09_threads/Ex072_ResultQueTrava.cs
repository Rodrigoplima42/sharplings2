// Exercício 72: Travar a si mesmo
//
// Em um programa com janelas, uma thread só cuida da tela. A continuação de um
// await volta para ela.
//
// Aqui, essa thread fica parada em .Result, esperando a tarefa. E a tarefa
// espera a thread ficar livre para poder terminar.

using System.Collections.Concurrent;

string rotulo = "carregando";

bool terminou = Tela.Rodar(async () =>
{
    rotulo = Buscar().Result; // TODO: espere sem prender a thread da tela
});

Teste.Igual(terminou, true);
Teste.Igual(rotulo, "pronto");

static async Task<string> Buscar()
{
    await Task.Delay(50);
    return "pronto"; // esta linha volta para a thread da tela
}

// Uma thread que só atende uma fila de recados, como a de um programa com janelas.
class Tela : SynchronizationContext
{
    private readonly BlockingCollection<Action> fila = [];

    public override void Post(SendOrPostCallback acao, object? estado) =>
        fila.Add(() => acao(estado));

    /// <summary>Roda a ação nessa thread e diz se ela terminou em até 1 segundo.</summary>
    public static bool Rodar(Func<Task> acao)
    {
        var tela = new Tela();
        var thread = new Thread(() =>
        {
            SetSynchronizationContext(tela);
            Task tarefa = acao();
            while (!tarefa.IsCompleted)
            {
                if (tela.fila.TryTake(out var recado, 10)) recado();
            }
        }) { IsBackground = true };
        thread.Start();
        return thread.Join(1000);
    }
}
