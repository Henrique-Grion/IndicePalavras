namespace IndicePalavras;

public class Ocorrencia(int linha, int coluna)
{
    public int Linha { get; set; } = linha;

    public int Coluna { get; set; } = coluna;

    public override string ToString()
    {
        return $"Linha {Linha}, Coluna {Coluna}";
    }
}

public class Palavra : IComparable<Palavra>
{
    public string Texto { get; }

    public List<Ocorrencia> Ocorrencias { get; } = [];

    public Palavra(string texto)
    {
        Texto = texto;
    }

    public int CompareTo(Palavra? other)
    {
        return string.Compare(
            Texto,
            other?.Texto,
            StringComparison.OrdinalIgnoreCase
        );
    }

    public override string ToString()
    {
        return Texto;
    }
}