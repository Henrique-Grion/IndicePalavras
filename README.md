# IndicePalavras

## Introdução

A fim de realizar a indexação de um arquivo texto de forma a tornar buscas sequenciais por determinadas palavras com performance e eficiência, este projeto utilizará como estrutura de dados principal uma **árvore binária balanceada AVL**.

A escolha dessa estrutura de dados se deve principalmente ao seu auto balanceamento, que por mais que tenha uma complexidade adicional durante o armazenamento dos dados, já que o balanceamento ocorre a cada inserção, uma vez balanceada a árvore possui uma complexidade máxima de busca de um de seus elementos de `O(log n)`, o que favorece buscas frequentes em uma estrutura já montada.

Outro importante fator para a escolha da seguinte estrutura de dados se deve à sua menor complexidade de implementação em relação às outras árvores estudadas na disciplina de Estrutura de Dados 2, como a Red-Black e as árvores B e B+. Embora estas sejam mais performáticas em determinados cenários, sua alta complexidade dificulta o entendimento completo do algoritmo, o que perde sentido quando o objetivo principal também é o aprendizado.

## Estruturas de dados

O sistema será composto por duas estruturas principais.

### Árvore AVL

A árvore AVL será responsável por armazenar as palavras encontradas no texto. Cada nó da árvore representará uma palavra distinta.

A ordenação alfabética das palavras permitirá localizar rapidamente qualquer termo pesquisado utilizando busca binária balanceada.

Cada nó da árvore conterá:

- Palavra indexada;
- Fator de balanceamento ou altura;
- Ponteiro para o filho esquerdo;
- Ponteiro para o filho direito;
- Ponteiro para uma lista encadeada contendo as ocorrências da palavra.

### Lista Encadeada

A lista encadeada armazenará todas as ocorrências de uma palavra dentro do texto.

Cada elemento da lista poderá armazenar informações como:

- Número da linha;
- Posição da palavra na linha;
- Referência para a próxima ocorrência.

Dessa forma, palavras repetidas não precisam ser inseridas várias vezes na árvore. Apenas uma nova ocorrência é adicionada à lista associada ao nó correspondente.

## Justificativa da escolha

A escolha da árvore AVL como estrutura principal para a indexação das palavras foi motivada pelo equilíbrio entre desempenho, eficiência e facilidade de implementação. Como o objetivo do projeto é permitir a realização de diversas consultas sobre um conjunto de dados previamente carregado, torna-se importante utilizar uma estrutura que garanta tempos de busca previsíveis e reduzidos.

Diferentemente de uma árvore binária de busca comum, que pode degradar para uma estrutura semelhante a uma lista encadeada em casos desfavoráveis, a árvore AVL mantém seu balanceamento por meio de rotações executadas durante as operações de inserção e remoção. Dessa forma, a altura da árvore permanece proporcional a `log n`, garantindo complexidade de busca `O(log n)` mesmo para grandes volumes de dados.

As listas encadeadas complementam a solução armazenando as múltiplas ocorrências de uma mesma palavra. Essa abordagem evita a duplicação de nós na árvore e reduz o espaço necessário para representar palavras repetidas ao longo do texto.

Outras estruturas analisadas, como árvores Red-Black, B e B+, também oferecem excelente desempenho para operações de busca. Entretanto, as árvores Red-Black apresentam regras de balanceamento mais complexas, enquanto as árvores B e B+ são mais adequadas para aplicações que envolvem armazenamento secundário, como bancos de dados e sistemas de arquivos, onde o acesso ao disco é um fator relevante.

Além disso, a árvore AVL apresenta um balanceamento mais rigoroso do que a árvore Red-Black, resultando em uma menor altura média da estrutura e, consequentemente, em buscas potencialmente mais rápidas. Como o sistema realiza uma única etapa de indexação seguida de múltiplas consultas, optou-se por privilegiar a eficiência das buscas em detrimento de um pequeno aumento no custo das inserções.

## Comparação com alternativa não escolhida

A principal alternativa considerada foi a árvore Red-Black.

| Critério | AVL | Red-Black |
|-----------|------|------------|
| Complexidade de implementação | Menor | Maior |
| Balanceamento | Mais rigoroso | Menos rigoroso |
| Velocidade de busca | Melhor | Boa |
| Velocidade de inserção | Boa | Melhor |
| Objetivo didático | Excelente | Média |

Como o sistema realizará muito mais consultas do que inserções após a indexação inicial, a AVL mostrou-se mais adequada para o problema.

## Complexidade

Considere:

- `n` = número de palavras distintas;
- `m` = número total de palavras do texto.

### Construção do índice

Para cada palavra lida:

- Busca na árvore: `O(log n)`
- Inserção na árvore (caso não exista): `O(log n)`
- Inserção na lista de ocorrências: `O(1)`

Portanto, a construção completa do índice possui complexidade aproximada de:

```
O(m log n)
```

### Busca de uma palavra

A localização do nó na árvore AVL possui complexidade:

```
O(log n)
```

Após localizar a palavra, todas as ocorrências podem ser percorridas pela lista encadeada:

```
O(k)
```

onde `k` representa a quantidade de ocorrências da palavra.

Complexidade total:

```
O(log n + k)
```

### Espaço

A árvore armazena cada palavra distinta uma única vez:

```
O(n)
```

As listas armazenam todas as ocorrências encontradas:

```
O(m)
```

Logo, o consumo total de memória é:

```
O(n + m)
```

## Esboço da estrutura

```mermaid
classDiagram

class AVLNo {
    string palavra
    int altura
    AVLNo menor
    AVLNo maior
    OcorrenciaNo ocorrencias
}

class OcorrenciaNo {
    int linha
    int posicao
    OcorrenciaNo proxima
}

AVLNo --> OcorrenciaNo : possui
```

### Exemplo conceitual

```text
                    "estrutura"
                   /           \
              "algoritmo"     "texto"
                                   |
                             Ocorrências
                                   |
                          +----------------+
                          | linha: 3 pos:5 |
                          +----------------+
                                   |
                          +----------------+
                          | linha: 8 pos:2 |
                          +----------------+
                                   |
                                 NULL
```

## Referências

CORMEN, Thomas H.; LEISERSON, Charles E.; RIVEST, Ronald L.; STEIN, Clifford. **Algoritmos: Teoria e Prática**. 3. ed. Rio de Janeiro: Elsevier, 2012.

GOODRICH, Michael T.; TAMASSIA, Roberto; GOLDWASSER, Michael H. **Estruturas de Dados e Algoritmos em Java**. 6. ed. Porto Alegre: Bookman, 2013.

WEISS, Mark Allen. **Data Structures and Algorithm Analysis**. 4. ed. Pearson, 2014.