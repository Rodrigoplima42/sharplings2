// Exercício 15: Sair da lista
//
// O contador devia ouvir só a primeira medida e depois sair. Mas continua
// recebendo os avisos.
//
// Duas lambdas escritas com o mesmo texto são duas funções diferentes.

int avisos = 0;
var sensor = new Sensor();
Action<int> contar = valor => avisos++;

sensor.Mediu += contar;
sensor.Medir(20);
sensor.Mediu -= valor => avisos++; // TODO: tire a função que entrou
sensor.Medir(25);

Teste.Igual(avisos, 1);

class Sensor
{
    public event Action<int>? Mediu;

    public void Medir(int valor) => Mediu?.Invoke(valor);
}
