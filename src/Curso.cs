namespace Sharplings2;

/// <summary>A lista de exercícios e o progresso do aluno.</summary>
sealed class Curso
{
    private readonly string arquivoProgresso;
    private readonly SortedSet<string> feitos = new(StringComparer.Ordinal);

    public Curso(string raiz)
    {
        arquivoProgresso = Path.Combine(raiz, ".progresso");
        Exercicios = Directory
            .GetFiles(Path.Combine(raiz, "conteudo", "originais"), "*.cs", SearchOption.AllDirectories)
            .Order(StringComparer.Ordinal)
            .Select(a => new Exercicio(raiz,
                Path.GetFileName(Path.GetDirectoryName(a)!), Path.GetFileNameWithoutExtension(a)))
            .ToList();
        if (File.Exists(arquivoProgresso)) feitos.UnionWith(File.ReadAllLines(arquivoProgresso));
    }

    public IReadOnlyList<Exercicio> Exercicios { get; }

    public IEnumerable<IGrouping<string, Exercicio>> PorTopico => Exercicios.GroupBy(e => e.Topico);

    public int TotalFeitos => Exercicios.Count(Feito);

    public bool Feito(Exercicio e) => feitos.Contains(e.Nome);

    public Exercicio? PorNumero(int numero) => Exercicios.FirstOrDefault(e => e.Numero == numero);

    public Exercicio? PrimeiroPendente() => Exercicios.FirstOrDefault(e => !Feito(e));

    /// <summary>O próximo pendente depois do atual; se não houver, volta aos que foram pulados.</summary>
    public Exercicio? ProximoPendente(Exercicio atual) =>
        Exercicios.FirstOrDefault(e => e.Numero > atual.Numero && !Feito(e)) ?? PrimeiroPendente();

    /// <summary>Cria em exercicios/ as cópias que ainda não existem, sem tocar nas que o aluno já editou.</summary>
    public void PrepararExercicios()
    {
        foreach (var e in Exercicios) GarantirArquivo(e);
    }

    public void GarantirArquivo(Exercicio e)
    {
        if (!File.Exists(e.Arquivo)) CopiarOriginal(e);
    }

    public void MarcarFeito(Exercicio e)
    {
        if (feitos.Add(e.Nome)) Salvar();
    }

    public void Recomecar(Exercicio e)
    {
        CopiarOriginal(e);
        if (feitos.Remove(e.Nome)) Salvar();
    }

    public void RecomecarTudo()
    {
        foreach (var e in Exercicios) CopiarOriginal(e);
        feitos.Clear();
        Salvar();
    }

    private static void CopiarOriginal(Exercicio e)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(e.Arquivo)!);
        File.Copy(e.Original, e.Arquivo, overwrite: true);
    }

    private void Salvar() => File.WriteAllLines(arquivoProgresso, feitos);
}
