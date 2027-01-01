// Exercício 32: A cópia que mexe no original
//
// O with copia o pedido, mas a lista de itens continua sendo uma só, vista
// pelos dois. Por isso o doce da Bia foi parar no pedido da Ana.

var daAna = new Pedido("Ana", ["pão", "café"]);
var daBia = daAna with { Cliente = "Bia" }; // TODO: dê à cópia uma lista só dela

daBia.Itens.Add("doce");

Teste.MesmosItens(daBia.Itens, ["pão", "café", "doce"]);
Teste.MesmosItens(daAna.Itens, ["pão", "café"]);

record Pedido(string Cliente, List<string> Itens);
