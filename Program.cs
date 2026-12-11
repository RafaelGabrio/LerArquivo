using LerArquivo.models;

try
{
    //###Leitura arquivo sem classe###
    string[] linhas = File.ReadAllLines("arquivos/arquivoLeitura.txt");

    foreach (string linha in linhas)
    {
        Console.WriteLine(linha);
    }

    //###Leitura arquivo com classe e tupla###
    LeituraArquivo leitura = new LeituraArquivo();
    var (sucesso, linhasArquivo, quantidadeLinhas) = leitura.LerArquivo("arquivos/arquivoLeitura.txt");

    if (sucesso)
    {
        Console.WriteLine($"Quantidade de linhas: {quantidadeLinhas}");
        foreach (string linha in linhasArquivo)
        {
            Console.WriteLine(linha);
        }
    }
    else
    {
        Console.WriteLine("Não foi possível ler o arquivo.");
    }
}
catch (System.IO.FileNotFoundException ex)
{
    Console.WriteLine($"Arquivo não encontrado: {ex.Message}");
}
catch (System.IO.DirectoryNotFoundException ex)
{
    Console.WriteLine($"Caminho não encontrado: {ex.Message}");
}
catch (System.Exception ex)
{
    Console.WriteLine($"Ocorreu um erro: {ex.Message}");
}
finally
{
    Console.WriteLine("Execução finalizada.");
}