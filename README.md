<p align="center">
  <img src="logo.svg" alt="sharplings2" width="520">
</p>

80 exercícios de C# avançado, a continuação do
[sharplings](https://github.com/Rodrigoplima42/sharplings). Cada um é um programa quebrado ou
incompleto: você conserta, salva e vê o resultado na hora.

É para quem já conhece o básico: classes, interfaces, records, listas, lambdas e um pouco de LINQ.

> [!IMPORTANT]
> - **Tudo aqui foi gerado por IA:** o código, os exercícios, as soluções, as
>   dicas, a teoria, a logo e este texto, com o Claude Code, da Anthropic. Pode
>   haver erros.
> - **Só funciona em Linux.**
> - **Inspirado no [rustlings](https://github.com/rust-lang/rustlings)**, os exercícios
>   de Rust que deram origem à ideia. Este projeto não é oficial nem tem ligação
>   com ele.

## O que instalar

| Programa | Para quê | Confira com |
|----------|----------|-------------|
| **SDK do .NET 10** ou mais novo | compila e roda os exercícios; só o runtime não basta | `dotnet --version` |

No Fedora:

```sh
sudo dnf install dotnet-sdk-10.0
```

Em outra distribuição, instale os mesmos programas pelo gerenciador de pacotes e
confira a versão. Se a de lá for mais antiga, veja [como instalar a nova](https://dotnet.microsoft.com/download).
Não há mais nenhuma dependência.

## Como usar

```sh
git clone https://github.com/Rodrigoplima42/sharplings2.git
cd sharplings2
./sharplings2
```

Deixe o programa aberto em um terminal e edite, no seu editor, o arquivo que
ele indicar dentro de `exercicios/`. A cada vez que você salva, ele compila e
roda de novo. Na primeira vez, ele leva alguns segundos para compilar a si
mesmo.

A pasta `exercicios/` é criada na primeira vez que você roda. Ela e o seu
progresso ficam só no seu computador: o git ignora os dois.

| Tecla | O que faz |
|-------|-----------|
| `d` | **Dica.** Explica em português o erro atual e mostra uma dica. Aperte de novo para a próxima, cada vez mais direta |
| `e` | **Teoria.** Explica o que está por trás do exercício, com outro exemplo e os enganos mais comuns. Aperte de novo para voltar |
| `n` | Vai para o próximo, depois que o exercício passa |
| `p` | Pula o exercício e deixa para depois |
| `l` | Mostra o progresso e permite ir para qualquer exercício |
| `r` | Recomeça o exercício do zero (pede confirmação) |
| `t` | Reseta tudo: devolve todos os exercícios ao original e zera o progresso (pede para digitar `sim`) |
| `s` | Sai. O progresso fica salvo |

Também há comandos avulsos, como `./sharplings2 rodar 12`, `./sharplings2 dica 12` e
`./sharplings2 teoria 12`. Veja todos com `./sharplings2 ajuda`.

Cada exercício também é um programa completo: `dotnet run arquivo.cs` funciona.

## O que ele faz diferente do normal

- **Alguns avisos reprovam.** O C# só avisa, mas deixa passar, coisas que quase
  sempre são engano: usar algo que pode ser `null`, código depois do `return`,
  `=` no lugar de `==`, um `await` esquecido. Aqui elas contam como erro.
- **O idioma é sempre português.** Ele decide como os números aparecem: 2.5 é
  mostrado como `2,5`, em qualquer computador.

## Temas

| Exercícios | Tema |
|-----------|------|
| 1 a 8 | Genéricos: restrições, interfaces, variância |
| 9 a 15 | Delegates e eventos |
| 16 a 26 | LINQ avançado e `yield` |
| 27 a 34 | Pattern matching e records |
| 35 a 45 | Async: `WhenAll`, cancelamento, `IAsyncEnumerable` |
| 46 a 53 | Desempenho: structs, `Span<T>`, alocação |
| 54 a 58 | Reflection e atributos |
| 59 a 65 | Injeção de dependência e testes, feitos à mão |
| 66 a 72 | Threads: `lock`, `Interlocked`, deadlock, `Parallel` |
| 73 a 80 | Projeto final: um interpretador para uma linguagem pequena |

## Como mexer no conteúdo

- `conteudo/originais`: os exercícios como o aluno os recebe. São copiados para
  `exercicios/`, e só o que ainda não existe lá é copiado.
- `conteudo/solucoes`: uma solução para cada exercício.
- `conteudo/dicas`: as dicas, da mais leve à mais direta, separadas por `~`.
- `conteudo/teoria`: a teoria de cada exercício. A primeira linha é o título, e as
  linhas recuadas com 4 espaços são código.
- `lib/Teste.cs`: as verificações que os exercícios usam.
- `lib/Vigia.cs`: anota a exceção que derrubou o programa e em que linha.
- `src/Explicador.cs`: a explicação de cada erro.
- `src/Realce.cs`: as cores dos exemplos de código da teoria.
- `Directory.Build.props`: os avisos que reprovam. Também é o que faz o
  `dotnet` e o editor conhecerem o `Teste`.
- `logo.svg` e `icone.svg`: a logo, com e sem o nome.

A ordem é a do nome dos arquivos. No cabeçalho de um exercício, o bloco
`// Saída esperada:` é comparado com o que o programa imprime, e o bloco
`// Entrada do programa:` é o que ele recebe como se fosse digitado.

Depois de mudar algo, rode `./sharplings2 validar`, ou `./sharplings2 validar 12 13`
para conferir só alguns: ele confere se todo original falha, se toda solução
passa, se todo erro tem explicação e se nenhuma teoria está faltando. O código do
próprio sharplings2 é recompilado sozinho quando muda.

## Licença

[MIT](LICENSE). Você pode usar, modificar e distribuir à vontade, mantendo o aviso
da licença. O projeto é entregue como está, sem nenhuma garantia, e o autor não
se responsabiliza por problemas causados pelo uso.
