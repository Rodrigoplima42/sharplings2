using static Sharplings2.Terminal;

namespace Sharplings2;

/// <summary>Observa o arquivo do exercício atual, reavalia a cada vez que é salvo e responde às teclas.</summary>
sealed class ModoInterativo(Curso curso, Executor executor, Terminal terminal, Exercicio inicial)
{
    private const int IntervaloMs = 200;
    private const int EstabilizarMs = 40;

    private Exercicio atual = inicial;
    private Resultado resultado = new Falhou("", null);
    private byte[] conteudo = [];
    private int dicasVisiveis;
    private bool confirmandoRecomeco;
    private bool naTeoria;
    private string aviso = "";

    public void Rodar()
    {
        IrPara(inicial);
        while (true)
        {
            char? tecla = terminal.Tecla(IntervaloMs);
            if (tecla == null)
            {
                if (ArquivoMudou()) Avaliar();
            }
            else if (!Tratar(char.ToLowerInvariant(tecla.Value)))
            {
                return;
            }
        }
    }

    /// <summary>Devolve false quando é hora de sair.</summary>
    private bool Tratar(char tecla)
    {
        bool confirmou = confirmandoRecomeco && tecla == 'r';
        bool estavaNaTeoria = naTeoria;
        if (tecla != Enter)
        {
            confirmandoRecomeco = false;
            naTeoria = false;
            aviso = "";
        }
        switch (tecla)
        {
            case 'd':
                if (dicasVisiveis == atual.Dicas().Length) aviso = "Essas são todas as dicas deste exercício.";
                else dicasVisiveis++;
                Desenhar();
                break;
            case 'e':
                naTeoria = !estavaNaTeoria;
                Desenhar();
                break;
            case 'n':
                if (resultado is Passou) return Avancar();
                aviso = "Este ainda não passou. Para deixar para depois, aperte p.";
                Desenhar();
                break;
            case 'p':
                return Avancar();
            case 'l':
                EscolherNoMapa();
                break;
            case 'r' when confirmou:
                curso.Recomecar(atual);
                IrPara(atual);
                break;
            case 'r':
                confirmandoRecomeco = true;
                aviso = "Isso apaga o que você escreveu neste exercício. Aperte r de novo para confirmar.";
                Desenhar();
                break;
            case 't':
                ConfirmarRecomecoDeTudo();
                break;
            case 's' or 'q' or Terminal.Fim:
                return false;
            default:
                naTeoria = estavaNaTeoria; // a tela continua como está
                break;
        }
        return true;
    }

    private bool Avancar()
    {
        var proximo = curso.ProximoPendente(atual);
        if (proximo == null)
        {
            Console.WriteLine();
            Tela.Fim();
            return false;
        }
        IrPara(proximo);
        return true;
    }

    private void IrPara(Exercicio exercicio)
    {
        atual = exercicio;
        dicasVisiveis = 0;
        Avaliar();
    }

    private void Avaliar()
    {
        aviso = "";
        confirmandoRecomeco = false;
        naTeoria = false;
        terminal.Limpar();
        Tela.Cabecalho(curso, atual);
        Console.WriteLine(Apagado("Compilando..."));
        curso.GarantirArquivo(atual);
        conteudo = File.ReadAllBytes(atual.Arquivo);
        resultado = executor.Avaliar(atual, atual.Arquivo);
        if (resultado is Passou) curso.MarcarFeito(atual);
        Desenhar();
    }

    private void Desenhar()
    {
        terminal.Limpar();
        Tela.Cabecalho(curso, atual);
        if (naTeoria) Tela.Teoria(atual);
        else DesenharResultado();
        if (aviso != "")
        {
            Console.WriteLine();
            Console.WriteLine(Amarelo(aviso));
        }
        Console.WriteLine();
        Console.WriteLine(Botoes());
    }

    private void DesenharResultado()
    {
        Tela.Mostrar(resultado);
        if (resultado is Passou) Tela.Solucao(atual);
        if (dicasVisiveis > 0) Tela.Dicas(atual, resultado, dicasVisiveis);
    }

    /// <summary>Em duas linhas, para caber em 80 colunas: as do exercício e as do curso.</summary>
    private string Botoes()
    {
        string linhas = Botao('d', dicasVisiveis == 0 ? "dica" : "mais dica")
            + Botao('e', naTeoria ? "voltar" : "teoria")
            + (resultado is Passou ? Botao('n', "próximo") : Botao('p', "pular")) + "\n"
            + Botao('l', "lista") + Botao('r', "recomeçar") + Botao('t', "resetar tudo") + Botao('s', "sair");
        return terminal.TeclaDireta ? linhas : linhas + Apagado("(tecla + Enter)");
    }

    private static string Botao(char tecla, string nome) => $"{Negrito($"[{tecla}]")} {nome}  ";

    private void EscolherNoMapa()
    {
        terminal.Limpar();
        Tela.Mapa(curso, atual);
        Console.Write("Número do exercício + Enter para ir, ou só Enter para voltar: ");

        string numero = Digitar(3, char.IsAsciiDigit);
        var destino = numero == "" ? null : curso.PorNumero(int.Parse(numero));
        if (destino != null)
        {
            IrPara(destino);
            return;
        }
        if (numero != "") aviso = $"Não existe o exercício {numero}.";
        Desenhar();
    }

    /// <summary>Pede a palavra inteira, e não só uma tecla, porque apaga o trabalho do curso todo.</summary>
    private void ConfirmarRecomecoDeTudo()
    {
        terminal.Limpar();
        Tela.Mapa(curso, atual);
        Console.WriteLine(Amarelo("Isso apaga o que você escreveu em TODOS os exercícios e volta ao primeiro."));
        Console.WriteLine(Amarelo("Não dá para desfazer."));
        Console.WriteLine();
        Console.Write("Digite sim + Enter para confirmar, ou só Enter para voltar: ");

        if (Digitar(3, char.IsAsciiLetter).Equals("sim", StringComparison.OrdinalIgnoreCase))
        {
            curso.RecomecarTudo();
            IrPara(curso.Exercicios[0]);
        }
        else
        {
            Desenhar();
        }
    }

    /// <summary>O que foi digitado até o Enter, só com as teclas aceitas, ou "" se a pessoa desistiu com Esc.</summary>
    private string Digitar(int limite, Predicate<char> aceita)
    {
        if (!terminal.TeclaDireta) terminal.Tecla(); // o Enter que veio junto com a tecla do menu

        string digitado = "";
        while (true)
        {
            char tecla = terminal.Tecla();
            if (tecla == Enter) return digitado;
            if (tecla is Esc or Terminal.Fim) return "";
            if (tecla is '\x7f' or '\b' && digitado != "")
            {
                digitado = digitado[..^1];
                Ecoar("\b \b");
            }
            else if (digitado.Length < limite && aceita(tecla))
            {
                digitado += tecla;
                Ecoar(tecla.ToString());
            }
        }
    }

    private void Ecoar(string texto)
    {
        if (terminal.TeclaDireta) Console.Write(texto);
    }

    /// <summary>Compara o conteúdo, e não a data, para não reavaliar quando nada mudou de fato.</summary>
    private bool ArquivoMudou()
    {
        byte[]? lido = LerOuNulo();
        if (lido == null || lido.SequenceEqual(conteudo)) return false;
        // O editor pode estar no meio da gravação: espera o conteúdo parar de mudar.
        while (true)
        {
            Thread.Sleep(EstabilizarMs);
            byte[]? denovo = LerOuNulo();
            if (lido != null && denovo != null && lido.SequenceEqual(denovo)) return true;
            lido = denovo;
        }
    }

    /// <summary>Null se o arquivo sumiu por um instante, como quando o editor salva trocando o arquivo.</summary>
    private byte[]? LerOuNulo()
    {
        try
        {
            return File.ReadAllBytes(atual.Arquivo);
        }
        catch (IOException)
        {
            return null;
        }
    }
}
