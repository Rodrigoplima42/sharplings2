// Exercício 13: Ninguém está ouvindo
//
// O termômetro avisa quando a temperatura muda. Um evento em que ninguém se
// inscreveu vale null, e chamá-lo derrubaria o programa. Por isso o compilador
// não deixa.

var semOuvintes = new Termometro();
semOuvintes.Medir(20);

List<int> avisos = [];
var termometro = new Termometro();
termometro.Mudou += valor => avisos.Add(valor);
termometro.Medir(25);
termometro.Medir(25);
termometro.Medir(31);

Teste.MesmosItens(avisos, [25, 31]);

class Termometro
{
    private int atual;

    public event Action<int>? Mudou;

    public void Medir(int valor)
    {
        if (valor == atual) return;
        atual = valor;
        Mudou(valor); // TODO: só avise se houver alguém inscrito
    }
}
