// Exercício 5: Interfaces com tipos em aberto
//
// IConversor é um contrato com dois tipos em aberto: o que entra e o que sai.
// LeitorDeHoras já faz o que o contrato pede, mas nunca o assinou, e o método
// Converter só aceita quem assinou.

List<int> minutos = Converter(["01:30", "00:45"], new LeitorDeHoras());

Teste.MesmosItens(minutos, [90, 45]);

static List<TPara> Converter<TDe, TPara>(List<TDe> itens, IConversor<TDe, TPara> conversor)
{
    return itens.Select(conversor.Converter).ToList();
}

interface IConversor<TDe, TPara>
{
    TPara Converter(TDe valor);
}

class LeitorDeHoras // TODO: assine o contrato, dizendo os dois tipos
{
    public int Converter(string valor)
    {
        string[] partes = valor.Split(':');
        return int.Parse(partes[0]) * 60 + int.Parse(partes[1]);
    }
}
