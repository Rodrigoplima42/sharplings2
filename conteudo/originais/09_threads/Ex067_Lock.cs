// Exercício 67: O dinheiro que sumiu
//
// Quatro threads depositam 1 real, dez vezes cada. Deveriam ser 40, mas dois
// depósitos ao mesmo tempo leem o mesmo saldo, e um deles se perde.
//
// O lock deixa passar uma thread por vez.

int saldo = 0;
object trava = new();
using var largada = new Barrier(4); // faz as quatro começarem juntas

var threads = Enumerable.Range(0, 4).Select(_ => new Thread(Depositar)).ToList();
threads.ForEach(t => t.Start());
threads.ForEach(t => t.Join());

Teste.Igual(saldo, 40);

void Depositar()
{
    largada.SignalAndWait();
    for (int i = 0; i < 10; i++)
    {
        int lido = saldo; // TODO: só uma thread por vez pode fazer estas três linhas
        Thread.Sleep(1);
        saldo = lido + 1;
    }
}
