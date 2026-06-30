using System.Text;

namespace IndicePalavras;

public record Token(
    string Palavra,
    int Linha,
    int Coluna
);

public class Tokenizador(int bufferSize = 4096)
{
    private readonly int _bufferSize = bufferSize;

    public IEnumerable<Token> Tokenizar(string caminho)
    {
        using StreamReader reader = new(caminho);

        char[] buffer = new char[_bufferSize];
        StringBuilder palavra = new();

        int linha = 1;
        int coluna = 1;
        int inicioPalavra = 1;

        int lidos;

        while ((lidos = reader.Read(buffer, 0, buffer.Length)) > 0)
        {
            for (int i = 0; i < lidos; i++)
            {
                char c = buffer[i];

                // Ignora o \r para tratar corretamente arquivos Windows (\r\n)
                if (c == '\r')
                    continue;

                if (char.IsLetterOrDigit(c))
                {
                    if (palavra.Length == 0)
                        inicioPalavra = coluna;

                    palavra.Append(char.ToLowerInvariant(c));
                }
                else
                {
                    if (palavra.Length > 0)
                    {
                        yield return new Token(
                            palavra.ToString(),
                            linha,
                            inicioPalavra);

                        palavra.Clear();
                    }
                }

                if (c == '\n')
                {
                    linha++;
                    coluna = 1;
                }
                else
                {
                    coluna++;
                }
            }
        }

        if (palavra.Length > 0)
        {
            yield return new Token(
                palavra.ToString(),
                linha,
                inicioPalavra);
        }
    }
}