// Exercício 12: Um delegate, várias funções
//
// Quando o alarme toca, a luz deve acender e a sirene deve soar. Só a sirene
// funciona: ao guardar a segunda função, a primeira se perdeu.

List<string> registro = [];

Action alarme = () => registro.Add("luz acesa");
alarme = () => registro.Add("sirene ligada"); // TODO: some à primeira, em vez de trocar

alarme();

Teste.MesmosItens(registro, ["luz acesa", "sirene ligada"]);
