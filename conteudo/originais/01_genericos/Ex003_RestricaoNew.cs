// Exercício 3: Criando objetos de um tipo desconhecido
//
// CriarVarios enche uma lista com objetos novos, de um tipo escolhido por quem
// chama. Mas nem todo tipo pode ser criado sem argumentos, e o compilador não
// deixa arriscar.

List<Soldado> tropa = CriarVarios<Soldado>(3);

Teste.Igual(tropa.Count, 3);
Teste.Igual(tropa[0].Vida, 100);

static List<T> CriarVarios<T>(int quantos) // TODO: exija um construtor vazio
{
    List<T> lista = [];
    for (int i = 0; i < quantos; i++) lista.Add(new T());
    return lista;
}

class Soldado
{
    public int Vida { get; set; } = 100;
}
