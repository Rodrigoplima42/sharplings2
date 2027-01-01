// Exercício 69: Cada um com uma chave
//
// Duas transferências ao mesmo tempo, em sentidos contrários. Cada uma tranca a
// conta de origem e espera a outra conta, que já está trancada. Ninguém anda.
//
// Se todos trancarem na mesma ordem, isso não acontece.

var a = new Conta(1) { Saldo = 100 };
var b = new Conta(2) { Saldo = 100 };

var ida = new Thread(() => Transferir(a, b, 30)) { IsBackground = true };
var volta = new Thread(() => Transferir(b, a, 10)) { IsBackground = true };
ida.Start();
volta.Start();
bool acabaram = ida.Join(2000) && volta.Join(2000);

Teste.Igual(acabaram, true);
Teste.Igual(a.Saldo, 80);

static void Transferir(Conta de, Conta para, int valor)
{
    var (primeira, segunda) = (de, para); // TODO: a de menor Id sempre primeiro
    lock (primeira)
    {
        Thread.Sleep(100); // dá tempo de a outra thread chegar
        lock (segunda)
        {
            de.Saldo -= valor;
            para.Saldo += valor;
        }
    }
}

class Conta(int id)
{
    public int Id => id;
    public int Saldo { get; set; }
}
