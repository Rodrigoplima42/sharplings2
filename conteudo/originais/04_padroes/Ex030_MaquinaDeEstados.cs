// Exercício 30: A porta que não tranca
//
// O próximo estado da porta depende de duas coisas: como ela está e o que
// fazem com ela. O switch olha as duas ao mesmo tempo, em uma tupla.
//
// Falta a transição que tranca uma porta fechada.

Teste.Igual(Proximo("aberta", "fechar"), "fechada");
Teste.Igual(Proximo("fechada", "trancar"), "trancada");
Teste.Igual(Proximo("aberta", "trancar"), "aberta");
Teste.Igual(Proximo("trancada", "abrir"), "trancada");

static string Proximo(string estado, string acao) => (estado, acao) switch
{
    ("aberta", "fechar") => "fechada",
    ("fechada", "abrir") => "aberta",
    // TODO: a porta fechada pode ser trancada
    ("trancada", "destrancar") => "fechada",
    _ => estado,
};
