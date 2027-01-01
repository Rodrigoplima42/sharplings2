namespace Sharplings2;

/// <summary>O que aconteceu ao compilar e rodar um exercício.</summary>
abstract record Resultado;

sealed record Passou(string Saida) : Resultado;

sealed record NaoCompila(IReadOnlyList<Erro> Erros) : Resultado;

/// <summary>Compilou, mas uma verificação falhou ou uma exceção derrubou o programa.</summary>
sealed record Falhou(string Saida, Queda? Queda) : Resultado;

sealed record SaidaDiferente(string Esperada, string Obtida) : Resultado;

/// <summary>Não terminou sozinho: estourou o tempo ou imprimiu sem parar.</summary>
sealed record NaoTerminou(string Saida) : Resultado;

/// <summary>Um ponto do exercício. A linha é 0 quando o erro não é de nenhuma linha específica.</summary>
sealed record Local(int Linha, int Coluna, string Trecho);

/// <summary>Um erro do compilador, ou um aviso que aqui reprova. O código é algo como "CS1002".</summary>
sealed record Erro(string Codigo, string Mensagem, Local Local);

/// <summary>A exceção que derrubou o programa.</summary>
sealed record Queda(string Excecao, string Mensagem, Local Local);
