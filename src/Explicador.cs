using System.Text.RegularExpressions;

namespace Sharplings2;

/// <summary>Explica em português, sem jargão, os erros mais comuns do compilador e as exceções mais comuns.</summary>
static partial class Explicador
{
    public static string? Explicar(Resultado resultado) => resultado switch
    {
        NaoCompila(var erros) => Explicar(erros[0]),
        Falhou(_, Queda queda) => Explicar(queda),
        NaoTerminou => """
            O programa não parou sozinho e precisei encerrá-lo. Procure um laço cuja condição
            nunca fica falsa, ou uma espera por algo que nunca acontece.
            """,
        _ => null,
    };

    private static string? Explicar(Queda queda) => queda.Excecao switch
    {
        "NullReferenceException" => """
            Você usou algo que vale null, ou seja, que não aponta para objeto nenhum.
            """,
        "IndexOutOfRangeException" => """
            Você pediu uma posição que não existe. As posições começam em 0, então a última é o
            tamanho menos 1.
            """,
        "ArgumentOutOfRangeException" => """
            Você passou um número fora do que é possível, como uma posição que não existe na
            lista ou um pedaço maior do que o texto.
            """,
        "StackOverflowException" => """
            Um método ficou chamando a si mesmo sem parar até acabar a memória da pilha.
            """,
        "FormatException" => """
            O programa tentou converter para número um texto que não é um número.
            """,
        "OverflowException" => """
            O número não cabe no tipo de destino.
            """,
        "KeyNotFoundException" => """
            Você pediu ao dicionário uma chave que não está lá.
            """,
        "InvalidOperationException" when queda.Mensagem.StartsWith("Collection was modified") => """
            A coleção foi alterada enquanto um foreach a percorria.
            """,
        "InvalidOperationException" when queda.Mensagem.StartsWith("Sequence contains") => """
            Você pediu um item, mas não havia nenhum que servisse (ou, com Single, havia mais de
            um).
            """,
        "InvalidOperationException" => """
            O objeto não aceita essa operação no estado em que está.
            """,
        "NotSupportedException" => """
            Esse objeto não aceita a operação. O caso típico é mudar o tamanho de algo fixo.
            """,
        "NotImplementedException" => """
            O programa chegou a um pedaço que ainda não foi escrito.
            """,
        "InvalidCastException" => """
            O objeto não é do tipo para o qual você tentou convertê-lo.
            """,
        "DivideByZeroException" => """
            Conta impossível: uma divisão inteira por zero.
            """,
        "ArgumentNullException" => """
            Um método recebeu null onde precisava de um valor.
            """,
        "ArgumentException" => """
            Um método recebeu um valor que não aceita, e avisou lançando uma exceção.
            """,
        "TimeoutException" => """
            A operação demorou mais do que o prazo, e o erro não foi tratado.
            """,
        "TargetException" => """
            Um método que pertence a um objeto foi chamado sem dizer em qual objeto.
            """,
        "TargetInvocationException" => """
            Um método chamado por reflection falhou. O erro de verdade está em InnerException.
            """,
        "TargetParameterCountException" => """
            O método chamado por reflection recebeu uma quantidade errada de argumentos.
            """,
        "AmbiguousMatchException" => """
            A busca por reflection achou mais de um resultado, mas só podia devolver um.
            """,
        "MissingMethodException" => """
            A classe não tem um construtor (ou método) que combine com o que foi pedido. O caso típico é
            criar, sem argumentos, um objeto que precisa deles.
            """,
        "AggregateException" => """
            Uma ou mais tarefas falharam. Os erros de verdade estão em InnerExceptions.
            """,
        "OperationCanceledException" => """
            O trabalho foi cancelado, e ninguém tratou o cancelamento.
            """,
        "TaskCanceledException" => """
            O trabalho foi cancelado, e ninguém tratou o cancelamento.
            """,
        "SynchronizationLockException" => """
            A thread tentou soltar uma trava que não era dela.
            """,
        "ObjectDisposedException" => """
            O objeto já foi fechado e não pode mais ser usado.
            """,
        "OutOfMemoryException" => """
            A memória acabou. Costuma ser uma lista ou um texto que cresce em um laço sem fim.
            """,
        _ => null,
    };

    private static string? Explicar(Erro erro) => erro.Codigo switch
    {
        // Sintaxe
        "CS1002" => """
            O C# esperava que a instrução acabasse nesse ponto. Quase sempre falta um ponto e
            vírgula. Se não for isso, há algo na linha que não é código C#.
            """,
        "CS1003" or "CS1001" or "CS1026" or "CS1514" or "CS1515" or "CS1031" or "CS1073" => """
            O compilador esperava outra coisa nesse ponto. Olhe um pouco antes de onde ele
            aponta: costuma faltar ou sobrar um símbolo, uma aspa ou um nome.
            """,
        "CS1525" or "CS1519" or "CS1056" or "CS8124" => """
            O compilador achou algo que não encaixa nesse lugar. Procure um símbolo trocado,
            sobrando ou faltando ali perto.
            """,
        "CS1513" => """
            O arquivo acabou antes da hora. Quase sempre falta fechar uma chave }.
            """,
        "CS1022" => """
            Sobrou alguma coisa depois do fim. Quase sempre há uma chave } a mais.
            """,
        "CS1035" => """
            Um comentário foi aberto com /* e nunca foi fechado com */.
            """,
        "CS1010" or "CS1039" => """
            Um texto entre aspas comuns precisa abrir e fechar na mesma linha.
            """,
        "CS1011" or "CS1012" => """
            Aspas simples guardam exatamente um caractere. Para textos, use aspas duplas.
            """,
        "CS1009" => """
            Dentro de um texto, a barra invertida começa um código especial, como \n. Essa
            combinação não existe.
            """,
        "CS1524" => """
            Um try sozinho não serve para nada: ele precisa de um catch ou de um finally depois.
            """,
        "CS8641" => """
            Esse else ficou sem par. Veja se as chaves do if fecham no lugar certo.
            """,
        "CS1529" => """
            As linhas de using vêm antes de qualquer outro código do arquivo.
            """,
        "CS8803" => """
            As instruções soltas vêm antes das classes e dos outros tipos. Passe esta parte para
            cima.
            """,
        "CS1520" => """
            Falta dizer o que o método devolve antes do nome dele. Se não devolve nada, é void.
            Se era para ser um construtor, o nome precisa ser igual ao da classe.
            """,
        "CS0106" or "CS0116" => """
            Isso não pode ficar nesse lugar. Um public ou private, por exemplo, só vale dentro de
            uma classe. Veja também se as chaves fecham onde deviam.
            """,
        "CS5001" => """
            O C# não achou nenhuma instrução para executar. O arquivo está vazio, ou tudo nele
            virou comentário ou definição de classe.
            """,
        "CS0201" => """
            Isso sozinho não faz nada, então não vale como instrução. Uma instrução precisa agir:
            guardar um valor, chamar um método, declarar uma variável...
            """,
        "CS0270" or "CS0650" => """
            O tamanho do array não entra no tipo da variável, e sim no new: int[] a = new int[3];
            """,

        // Nomes
        "CS0103" => """
            O C# não conhece esse nome neste ponto. Causas comuns: foi digitado diferente
            (maiúsculas e minúsculas contam), nunca foi declarado ou só existe dentro de outro
            bloco { }.
            """,
        "CS0246" or "CS0234" => """
            O C# não conhece esse tipo. Ou o nome foi digitado diferente, ou falta uma linha de
            using no começo do arquivo, ou o tipo ainda não foi criado.
            """,
        "CS1061" or "CS0117" or "CS1929" => """
            Esse tipo não tem nada com esse nome. Confira a grafia e de que tipo é o que vem antes
            do ponto.
            """,
        "CS0118" or "CS0119" => """
            Esse nome existe, mas é de outra espécie: um tipo no lugar de um valor, ou o contrário.
            """,
        "CS1955" => """
            Isso não é um método, então não leva parênteses.
            """,
        "CS0428" or "CS8974" => """
            Para chamar um método, é preciso pôr parênteses depois do nome, mesmo sem parâmetros.
            """,
        "CS0128" or "CS0136" => """
            Já existe uma variável com esse nome aqui. Para mudar o valor dela, não repita o tipo.
            """,
        "CS0100" or "CS0101" or "CS0102" => """
            Já existe algo com esse nome neste mesmo lugar.
            """,
        "CS0111" => """
            Já existe um método com esse nome e esses mesmos parâmetros. Dois métodos só podem ter
            o mesmo nome se a quantidade ou os tipos dos parâmetros forem diferentes.
            """,
        "CS0841" => """
            A variável só é criada mais abaixo. Ela precisa ser declarada antes de ser usada.
            """,

        // Tipos e valores
        "CS0029" or "CS0266" or "CS1503" => TiposNaoCombinam(erro),
        "CS0030" => """
            Não há como converter um desses tipos no outro, nem pedindo com parênteses.
            """,
        "CS0031" or "CS0220" or "CS1021" or "CS0652" => """
            O número não cabe nesse tipo. Um int vai até cerca de 2 bilhões.
            """,
        "CS0664" => """
            Um número com casas decimais, sem nada no final, é um double. Para ser decimal,
            precisa da letra m no final, como em 19.90m.
            """,
        "CS0019" or "CS0023" => """
            Esse operador não funciona com esses tipos. Confira se é o operador certo e de que
            tipo é cada lado.
            """,
        "CS0020" => """
            Conta impossível: uma divisão por zero.
            """,
        "CS0165" => """
            A variável foi declarada, mas pode chegar a essa linha sem nenhum valor. O C# não
            inventa um valor inicial para variáveis assim.
            """,
        "CS0815" when erro.Mensagem.Contains("void") => """
            Esse método é void, ou seja, não devolve nada. Não há resultado para guardar.
            """,
        "CS0815" or "CS0818" => """
            Com var, o C# descobre o tipo olhando o valor. Sem um valor claro na mesma linha, ele
            não tem de onde tirar o tipo.
            """,
        "CS0131" => """
            O que está à esquerda do = precisa ser algo que possa mudar, como uma variável. Uma
            constante ou o resultado de uma conta não podem.
            """,
        "CS0133" or "CS0145" => """
            Uma constante precisa nascer com um valor que já se saiba antes de o programa rodar.
            """,
        "CS0191" or "CS0200" or "CS8852" => """
            Isso só recebe um valor na criação do objeto, e depois não muda mais.
            """,
        "CS1656" => """
            A variável do foreach é só para leitura: mostra o item da vez, e não dá para trocá-la.
            """,
        "CS0021" => """
            Colchetes com posição só funcionam em arrays, listas, textos e parecidos.
            """,
        "CS0022" => """
            A quantidade de posições entre os colchetes não bate com a do array.
            """,
        "CS1586" => """
            Para criar um array vazio, é preciso dizer quantas posições ele tem, entre os
            colchetes.
            """,
        "CS9174" or "CS9176" => """
            Uma lista de valores entre colchetes só pode virar um array, uma List ou outra coleção.
            O tipo da variável precisa dizer qual.
            """,
        "CS1579" => """
            O foreach só percorre coleções, como arrays e listas, e isso não é uma.
            """,
        "CS0173" or "CS8506" => """
            As respostas possíveis são de tipos diferentes. Elas precisam ser todas do mesmo tipo.
            """,

        // Condicionais
        "CS0163" or "CS8070" => """
            Em C#, um caso do switch não continua no caso de baixo. Cada um precisa terminar,
            quase sempre com break ou return.
            """,
        "CS8509" => """
            Um switch que devolve valor precisa ter resposta para todos os casos possíveis. Algum
            ficou de fora: adicione o que falta ou um _ para todo o resto.
            """,
        "CS0152" or "CS8120" or "CS8510" => """
            Esse caso nunca seria escolhido: um caso acima dele já responde por esse valor.
            """,
        "CS0665" => """
            A condição usa =, que guarda um valor. Para comparar, use ==.
            """,
        "CS0642" => """
            Há um ponto e vírgula logo depois do if ou do laço, então ele não controla nada.
            """,

        // Métodos
        "CS1501" or "CS7036" or "CS1729" or "CS1739" or "CS1593" => """
            O método ou construtor existe, mas não com esses argumentos. Compare a quantidade, a
            ordem e os tipos do que você passou com o que ele pede.
            """,
        "CS0161" or "CS1643" => """
            O método prometeu devolver um valor, mas há um caminho que chega ao fim sem passar por
            um return.
            """,
        "CS0127" => """
            O método é void, ou seja, prometeu não devolver nada, mas o return traz um valor.
            """,
        "CS0126" => """
            O método prometeu devolver um valor, mas esse return não traz nenhum.
            """,
        "CS0162" => """
            Essa linha nunca seria executada: algo antes dela, como um return, já encerra o
            caminho.
            """,
        "CS0177" => """
            Um parâmetro out precisa receber um valor antes de o método terminar.
            """,
        "CS1620" => """
            O método pede esse argumento com ref ou out, e a palavra precisa aparecer também na
            chamada.
            """,
        "CS1615" => """
            A chamada usa ref ou out, mas o parâmetro do método não tem essa palavra.
            """,
        "CS1736" or "CS1737" or "CS1750" => """
            O valor padrão de um parâmetro precisa ser fixo e do mesmo tipo dele, e os parâmetros
            com valor padrão vêm depois dos outros.
            """,

        // Classes
        "CS0122" => """
            Isso é private, mesmo que a palavra não esteja escrita: só o código da própria classe
            pode usar. Ou falta um public, ou existe um método público que faz o que você quer.
            """,
        "CS0272" or "CS0271" => """
            A propriedade pode ser lida daqui, mas só a própria classe pode mudá-la. Procure um
            método da classe que faça isso.
            """,
        "CS0120" or "CS0236" => """
            Isso pertence a cada objeto, mas está sendo usado sem objeto nenhum. Ou use por meio de
            um objeto, ou declare como static.
            """,
        "CS0176" => """
            Isso é static, ou seja, pertence à classe. Use pelo nome da classe, e não pelo de um
            objeto.
            """,
        "CS0708" => """
            Em uma classe static, tudo precisa ser static também.
            """,
        "CS1106" => """
            Um método de extensão precisa estar em uma classe static, fora de outras classes.
            """,
        "CS1717" => """
            A linha guarda um valor nele mesmo, então nada muda. Quando o campo e o parâmetro têm o
            mesmo nome, o campo se escreve com this.
            """,
        "CS1612" => """
            Isso devolve uma cópia, e mudar a cópia não mudaria o original.
            """,
        "CS8618" => """
            Esse campo ou propriedade não deveria ser null, mas o objeto nasce sem nenhum valor
            nele. Dê um valor inicial ou preencha-o no construtor.
            """,

        // Herança e interfaces
        "CS0506" => """
            O método da mãe não permite ser trocado. Para permitir, ele precisa de virtual.
            """,
        "CS0115" => """
            O override diz que o método troca um herdado, mas não há nenhum com esse nome e esses
            parâmetros. Costuma ser erro de digitação.
            """,
        "CS0114" or "CS0108" => """
            Já existe um membro herdado com esse nome. Para trocá-lo pelo seu, falta override. Do
            jeito que está, são dois membros diferentes com o mesmo nome.
            """,
        "CS0534" or "CS0535" => """
            A classe prometeu ter um método, por causa da mãe ou da interface, mas ainda não o
            escreveu.
            """,
        "CS0737" => """
            O método existe, mas quem cumpre uma interface precisa declará-lo public.
            """,
        "CS0738" => """
            O método existe, mas devolve um tipo diferente do que a interface pede.
            """,
        "CS0507" or "CS0508" => """
            Um override precisa ter o mesmo acesso (como public) e devolver o mesmo tipo que o
            método da mãe.
            """,
        "CS0144" => """
            Uma classe abstrata ou interface é um molde incompleto: não dá para usar new nela, só
            em uma classe que a complete.
            """,
        "CS0500" or "CS0501" => """
            Um método abstract não tem corpo e termina em ponto e vírgula. Todos os outros precisam
            de um corpo entre chaves.
            """,
        "CS0513" => """
            Só uma classe abstract pode ter métodos abstract.
            """,
        "CS8858" => """
            O with só copia records e structs.
            """,

        // Genéricos, lambdas e exceções
        "CS0308" or "CS0305" => """
            A quantidade de tipos entre < > não bate com a que a classe ou o método declara. Se ela
            não declara nenhum, falta um <T> depois do nome.
            """,
        "CS0411" => """
            O C# não conseguiu descobrir os tipos sozinho. Confira se os valores e as lambdas que
            você passou são o que o método espera.
            """,
        "CS1662" => """
            A lambda não devolve o tipo que o método esperava. O Where, por exemplo, precisa de uma
            pergunta, que dá true ou false.
            """,
        "CS1674" => """
            O using só funciona com objetos que assinam IDisposable.
            """,

        // Avançado
        "CS0310" => """
            O tipo escolhido precisa ter um construtor público sem parâmetros, porque a restrição new()
            exige isso.
            """,
        "CS0311" or "CS0314" or "CS0315" or "CS0312" or "CS0313" => """
            O tipo escolhido não cumpre a restrição (o where) do método ou da classe genérica.
            """,
        "CS0452" => """
            Esse genérico só aceita classes, por causa do where T : class.
            """,
        "CS0453" => """
            Esse genérico só aceita structs, como int, por causa do where T : struct.
            """,
        "CS0704" => """
            O tipo T não promete ter esse membro static. Uma restrição (where) mais exigente pode
            garantir que ele existe.
            """,
        "CS0304" => """
            T pode ser qualquer tipo, até um sem construtor vazio. Para usar new T(), a declaração precisa
            prometer que ele existe.
            """,
        "CS0403" => """
            T pode ser um tipo que não aceita null, como int. Existe uma palavra que dá o valor vazio de
            qualquer tipo.
            """,
        "CS1961" or "CS1960" => """
            Um tipo marcado com out só pode sair da interface, e um marcado com in só pode entrar.
            """,
        "CS0070" or "CS0079" => """
            De fora da classe, um evento só aceita += e -=. Só a própria classe pode dispará-lo ou
            trocá-lo inteiro.
            """,
        "CS0123" or "CS0407" => """
            O método não combina com o delegate: compare os parâmetros e o tipo devolvido.
            """,
        "CS1624" => """
            Quem usa yield precisa devolver uma sequência: IEnumerable<tipo> ou, com await,
            IAsyncEnumerable<tipo>.
            """,
        "CS1622" => """
            Em um método com yield, cada valor sai com yield return, e o fim é yield break.
            """,
        "CS4008" => """
            Não dá para esperar um método async void: ele não devolve a Task que o await precisaria.
            """,
        "CS8414" or "CS8411" => """
            Essa sequência é assíncrona: cada item pode demorar. Ela é percorrida com await foreach.
            """,
        "CS8415" => """
            Essa sequência é comum: percorra com foreach, sem await.
            """,
        "CS8418" => """
            Esse objeto só sabe se fechar de forma assíncrona. Falta um await no using.
            """,
        "CS8417" => """
            Esse objeto só sabe se fechar do jeito comum: use using sem await.
            """,
        "CS1996" => """
            Não é permitido usar await dentro de um lock.
            """,
        "CS8345" => """
            Um Span só pode viver na pilha, então não serve de campo de uma classe.
            """,
        "CS8352" or "CS8347" or "CS8350" => """
            Esse Span aponta para uma memória que deixa de existir quando o método termina.
            """,
        "CS4012" or "CS4007" or "CS9202" or "CS8175" => """
            Um Span não pode atravessar um await nem ser guardado dentro de uma lambda.
            """,
        "CS0592" => """
            O atributo foi posto em um lugar que ele não aceita. O AttributeUsage dele diz onde pode ficar.
            """,
        "CS0579" => """
            Esse atributo só pode aparecer uma vez no mesmo lugar, a não ser que tenha AllowMultiple.
            """,
        "CS0182" => """
            O argumento de um atributo precisa ser um valor fixo, conhecido antes de o programa rodar.
            """,
        "CS8121" => """
            Um valor desse tipo nunca poderia ser do tipo que o padrão pede.
            """,
        "CS8985" or "CS8979" => """
            Um padrão de lista só serve para coleções com tamanho e posição, como arrays e List.
            """,
        "CS1604" or "CS1605" => """
            Isso é só para leitura e não pode ser mudado aqui.
            """,

        // async
        "CS4032" or "CS4033" or "CS4034" => """
            Só dá para usar await em um método declarado com async, que devolve Task ou Task<tipo>.
            """,
        "CS1983" => """
            Um método async devolve Task, se não tem resultado, ou Task<tipo>, se tem.
            """,
        "CS4014" => """
            O método foi chamado, mas ninguém espera ele terminar. Falta um await.
            """,

        // null
        "CS8600" or "CS8601" or "CS8602" or "CS8603" or "CS8604" or "CS8605" or "CS8625" or "CS8629" => """
            Esse valor pode ser null, e aqui ele não deveria ser. Confira antes com um if, use ??
            para dar um valor reserva ou ?. para só continuar se houver algo.
            """,
        "CS0472" => """
            Essa comparação com null dá sempre o mesmo resultado, porque esse tipo nunca é null.
            """,
        "CS1718" => """
            A comparação é de uma variável com ela mesma, então o resultado é sempre o mesmo.
            """,
        _ => null,
    };

    /// <summary>O mesmo erro tem causas bem diferentes conforme os tipos envolvidos.</summary>
    private static string TiposNaoCombinam(Erro erro)
    {
        var tipos = DoisTipos().Match(erro.Mensagem);
        return (tipos.Groups[1].Value, tipos.Groups[2].Value) switch
        {
            ("void", _) => """
                Você está usando o resultado de um método que é void, ou seja, que não devolve nada.
                """,
            (var de, _) when de.StartsWith("Task") => """
                Uma Task é só a promessa de um valor. Para esperar e receber o valor, use await.
                """,
            ("string", "int" or "long" or "double" or "decimal") => """
                Um texto não vira número sozinho, mesmo que só tenha dígitos. Para converter, use o
                Parse do tipo, como em int.Parse(texto).
                """,
            ("int", "bool") => """
                Aqui cabia uma pergunta, que dá true ou false, mas veio um número. Em uma condição,
                veja se você não usou =, que guarda, no lugar de ==, que compara.
                """,
            ("double" or "decimal" or "long" or "float", "int") => """
                Esse número pode não caber em um int, porque tem casas decimais ou é grande demais.
                Mude o tipo da variável ou, se aceita perder uma parte, converta com (int).
                """,
            _ => """
                Os tipos não combinam: um valor de um tipo foi parar onde o C# esperava outro. A
                mensagem diz primeiro o tipo que chegou e depois o tipo esperado.
                """,
        };
    }

    /// <summary>... "string" em "int" -> string, int. Vale para as aspas que o compilador usa em cada mensagem.</summary>
    [GeneratedRegex("""["'‘](.+?)["'’] \w+ ["'‘](.+?)["'’]""")]
    private static partial Regex DoisTipos();
}
