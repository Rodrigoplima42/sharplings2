// Exercício 41: Transformar um aviso em tarefa
//
// O sensor avisa por um evento, e o programa quer usar await. O método devolve
// a variável na hora, antes de o sensor medir qualquer coisa.
//
// Um TaskCompletionSource é uma promessa que você mesmo cumpre, quando quiser.

var sensor = new Sensor();
Task<int> medida = EsperarMedida(sensor);

sensor.Medir(37);

Teste.Igual(await medida, 37);

static Task<int> EsperarMedida(Sensor sensor)
{
    int valor = 0; // TODO: devolva uma promessa e cumpra-a quando o evento vier
    sensor.Mediu += v => valor = v;
    return Task.FromResult(valor);
}

class Sensor
{
    public event Action<int>? Mediu;

    public void Medir(int valor) => Mediu?.Invoke(valor);
}
