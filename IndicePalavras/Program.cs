using IndicePalavras;
using System.Diagnostics;

ArvoreAVL<Palavra> indice = new();

while (true)
{
    Console.Clear();

    Console.WriteLine("===============================");
    Console.WriteLine("    ÍNDICE DE PALAVRAS (AVL)");
    Console.WriteLine("===============================");
    Console.WriteLine("1 - Indexar arquivo");
    Console.WriteLine("2 - Buscar palavra");
    Console.WriteLine("3 - Exibir índice completo");
    Console.WriteLine("4 - Estatísticas");
    Console.WriteLine("5 - Remover palavra");
    Console.WriteLine("0 - Sair");
    Console.Write("\nEscolha: ");

    switch (Console.ReadLine())
    {
        case "1":
            IndexarArquivo(indice);
            break;

        case "2":
            BuscarPalavra(indice);
            break;

        case "3":
            MostrarIndice(indice);
            break;

        case "4":
            MostrarEstatisticas(indice);
            break;

        case "5":
            RemoverPalavra(indice);
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Pressione qualquer tecla...");
    Console.ReadKey();
}

static void IndexarArquivo(ArvoreAVL<Palavra> indice)
{
    Console.Write("Arquivo: ");
    string? caminho = Console.ReadLine();

    if (!File.Exists(caminho))
    {
        Console.WriteLine("Arquivo não encontrado.");
        return;
    }

    var tokenizador = new Tokenizador();

    int totalTokens = 0;

    Stopwatch sw = Stopwatch.StartNew();

    foreach (var token in tokenizador.Tokenizar(caminho))
    {
        totalTokens++;

        var no = indice.BuscarNo(new Palavra(token.Palavra));

        if (no == null)
        {
            Palavra palavra = new(token.Palavra);

            palavra.Ocorrencias.Add(
                new Ocorrencia(token.Linha, token.Coluna));

            indice.Inserir(palavra);
        }
        else
        {
            no.Valor.Ocorrencias.Add(
                new Ocorrencia(token.Linha, token.Coluna));
        }
    }

    sw.Stop();

    Console.WriteLine();
    Console.WriteLine("=== Benchmark de Indexação ===");
    Console.WriteLine($"Tempo total: {sw.Elapsed.TotalMilliseconds:F3} ms");
    Console.WriteLine($"Tempo total: {sw.Elapsed.TotalSeconds:F3} s");
    Console.WriteLine($"Palavras lidas: {totalTokens}");
    Console.WriteLine($"Palavras distintas: {indice.Contar}");
    Console.WriteLine($"Altura da AVL: {indice.Altura}");
    Console.WriteLine($"Média por palavra: {sw.Elapsed.TotalMilliseconds / totalTokens:F6} ms");
}

static void BuscarPalavra(ArvoreAVL<Palavra> indice)
{
    Console.Write("Palavra: ");

    string palavra = Console.ReadLine()!.ToLower();

    Stopwatch sw = Stopwatch.StartNew();

    var no = indice.BuscarNo(new Palavra(palavra));

    sw.Stop();

    Console.WriteLine();
    Console.WriteLine($"Tempo da busca: {sw.ElapsedTicks} ticks");
    Console.WriteLine($"Tempo da busca: {sw.Elapsed.TotalMilliseconds:F6} ms");
    Console.WriteLine($"Tempo da busca: {sw.Elapsed.TotalMicroseconds:F2} µs");

    if (no == null)
    {
        Console.WriteLine("Palavra não encontrada.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine($"Ocorrências: {no.Valor.Ocorrencias.Count}");

    foreach (var o in no.Valor.Ocorrencias)
        Console.WriteLine(o);
}

static void MostrarIndice(ArvoreAVL<Palavra> indice)
{
    Stopwatch sw = Stopwatch.StartNew();

    int palavras = 0;

    foreach (var palavra in indice.EmOrdem())
    {
        palavras++;

        Console.WriteLine(palavra.Texto);

        foreach (var o in palavra.Ocorrencias)
            Console.WriteLine($"   {o}");

        Console.WriteLine();
    }

    sw.Stop();

    Console.WriteLine();
    Console.WriteLine($"Percurso em ordem: {sw.Elapsed.TotalMilliseconds:F3} ms");
    Console.WriteLine($"Nós visitados: {palavras}");
}

static void MostrarEstatisticas(ArvoreAVL<Palavra> indice)
{
    Console.WriteLine("===== Estatísticas =====");
    Console.WriteLine($"Palavras distintas : {indice.Contar}");
    Console.WriteLine($"Altura da AVL      : {indice.Altura}");

    double ideal = Math.Log2(Math.Max(indice.Contar, 1));

    Console.WriteLine($"log₂(n) ideal      : {ideal:F2}");
    Console.WriteLine($"Altura / log₂(n)   : {(indice.Altura / ideal):F2}");
}

static void RemoverPalavra(ArvoreAVL<Palavra> indice)
{
    Console.Write("Palavra: ");

    string palavra = Console.ReadLine()!;

    indice.Remover(new Palavra(palavra));

    Console.WriteLine("Palavra removida.");
}