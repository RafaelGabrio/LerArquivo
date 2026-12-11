# LerArquivo

Projeto simples em C# que demonstra duas formas de ler um arquivo texto:

1. Leitura direta com `File.ReadAllLines`.
2. Leitura através da classe `LeituraArquivo`, que retorna uma tupla com o resultado.

## Como funciona

O programa lê o arquivo `arquivos/arquivoLeitura.txt`.

- Na primeira leitura, cada linha é exibida no terminal.
- Na segunda leitura, a classe `LeituraArquivo` retorna:
  - `Sucesso`: informa se a leitura foi concluída.
  - `Linhas`: contém todas as linhas do arquivo.
  - `QuantidadeLinhas`: contém o total de linhas.
- Erros de arquivo ou caminho não encontrado são tratados no `Program.cs`.
- A mensagem `Execução finalizada.` é exibida ao final, mesmo quando ocorre um erro.

## Estrutura

```text
LerArquivo/
├── Program.cs
├── LerArquivo.csproj
├── README.md
├── arquivos/
│   └── arquivoLeitura.txt
└── models/
    └── LeituraArquivo.cs
```

## Executando

No diretório do projeto, execute:

```bash
dotnet run
```

O projeto utiliza .NET 11.
