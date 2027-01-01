// Exercício 21: Chaves que se repetem
//
// O programa quer achar nomes pela primeira letra. Um dicionário aceita um
// valor só por chave, e há dois nomes com A.
//
// Um Lookup é parecido, mas cada chave leva a uma sequência de itens.

string[] nomes = ["Ana", "Bruno", "Alice"];

var porInicial = nomes.ToDictionary(nome => nome[0]); // TODO: aceite chaves repetidas

Teste.Igual(string.Join(" e ", porInicial['A']), "Ana e Alice");
