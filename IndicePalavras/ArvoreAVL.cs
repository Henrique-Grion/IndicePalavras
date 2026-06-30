namespace IndicePalavras;

public class ArvoreAVLNo<T>(T valor) where T : IComparable<T>
{
    public T Valor = valor;
    public ArvoreAVLNo<T>? Maior = null;
    public ArvoreAVLNo<T>? Menor = null;
    public int Altura = 1;

    public void AtualizarAltura()
    {
        Altura = Math.Max(Menor?.Altura ?? 0, Maior?.Altura ?? 0) + 1;
    }

    public int PegarFatorBalanceamento()
    {
        return (Menor?.Altura ?? 0) - (Maior?.Altura ?? 0);
    }
}

public class ArvoreAVL<T> where T : IComparable<T>
{
    private ArvoreAVLNo<T>? _raiz = null;

    public ArvoreAVL<T> Inserir(T valor)
    {
        _raiz = Inserir(_raiz, valor);
        return this;
    }

    private static ArvoreAVLNo<T>? Inserir(ArvoreAVLNo<T>? no, T valor)
    {
        if (no == null)
            return new ArvoreAVLNo<T>(valor);

        int comparacao = valor.CompareTo(no.Valor);

        if (comparacao < 0)
            no.Menor = Inserir(no.Menor, valor);
        else if (comparacao > 0)
            no.Maior = Inserir(no.Maior, valor);
        else
            return no;

        no.AtualizarAltura();

        return Balancear(no);
    }

    private static ArvoreAVLNo<T>? Balancear(ArvoreAVLNo<T>? no)
    {
        if (no == null) return null;

        int fator = no.PegarFatorBalanceamento();

        if (fator > 1 && no.Menor!.PegarFatorBalanceamento() >= 0)
            return RotacionarADireita(no);
        if (fator > 1 && no.Menor!.PegarFatorBalanceamento() < 0)
        {
            no.Menor = RotacionarAEsquerda(no.Menor);
            return RotacionarADireita(no);
        }
        if (fator < -1 && no.Maior!.PegarFatorBalanceamento() <= 0)
            return RotacionarAEsquerda(no);
        if (fator < -1 && no.Maior!.PegarFatorBalanceamento() > 0)
        {
            no.Maior = RotacionarADireita(no.Maior);
            return RotacionarAEsquerda(no);
        }

        return no;
    }

    private static ArvoreAVLNo<T>? RotacionarAEsquerda(ArvoreAVLNo<T>? x)
    {
        ArvoreAVLNo<T>? y = x?.Maior;
        ArvoreAVLNo<T>? t2 = y?.Menor;

        y?.Menor = x;
        x?.Maior = t2;

        x?.AtualizarAltura();
        y?.AtualizarAltura();

        return y;
    }

    private static ArvoreAVLNo<T>? RotacionarADireita(ArvoreAVLNo<T>? y)
    {
        ArvoreAVLNo<T>? x = y?.Menor;
        ArvoreAVLNo<T>? t2 = x?.Maior;

        x?.Maior = y;
        y?.Menor = t2;

        y?.AtualizarAltura();
        x?.AtualizarAltura();

        return x;
    }

    public ArvoreAVL<T> Remover(T valor)
    {
        _raiz = Remover(_raiz, valor);
        return this;
    }

    private static ArvoreAVLNo<T>? Remover(ArvoreAVLNo<T>? no, T valor)
    {
        if (no == null) return null;

        int comparacao = valor.CompareTo(no.Valor);

        if (comparacao < 0)
            no.Menor = Remover(no.Menor, valor);
        else if (comparacao > 0)
            no.Maior = Remover(no.Maior, valor);
        else
        {
            if (no.Menor == null) return no.Maior;

            if (no.Maior == null) return no.Menor;

            ArvoreAVLNo<T> sucessor = PegarMenor(no.Maior);
            no.Valor = sucessor.Valor;
            no.Maior = Remover(no.Maior, sucessor.Valor);
        }

        no.AtualizarAltura();

        return Balancear(no);
    }

    private static ArvoreAVLNo<T> PegarMenor(ArvoreAVLNo<T> node)
    {
        while (node.Menor != null)
            node = node.Menor;
        return node;
    }

    public T? Buscar(T valor)
    {
        var atual = _raiz;

        while (atual != null)
        {
            int comparacao = valor.CompareTo(atual.Valor);

            if (comparacao == 0)
                return atual.Valor;

            atual = comparacao < 0
                ? atual.Menor
                : atual.Maior;
        }

        return default;
    }

    public bool Contem(T valor)
    {
        return Buscar(valor) != null;
    }

    public IEnumerable<T> EmOrdem()
    {
        return EmOrdem(_raiz);
    }

    private static IEnumerable<T> EmOrdem(ArvoreAVLNo<T>? no)
    {
        if (no == null)
            yield break;

        foreach (T item in EmOrdem(no.Menor))
            yield return item;

        yield return no.Valor;

        foreach (T item in EmOrdem(no.Maior))
            yield return item;
    }

    public ArvoreAVLNo<T>? BuscarNo(T valor)
    {
        ArvoreAVLNo<T>? atual = _raiz;

        while (atual != null)
        {
            int comparacao = valor.CompareTo(atual.Valor);
            if (comparacao == 0)
                return atual;
            atual = comparacao < 0
                ? atual.Menor
                : atual.Maior;
        }

        return null;
    }

    public int Altura => _raiz?.Altura ?? 0;

    public int Contar => ContarNos(_raiz);

    private static int ContarNos(ArvoreAVLNo<T>? no)
    {
        if (no == null)
            return 0;

        return 1 + ContarNos(no.Menor) + ContarNos(no.Maior);
    }
}
