using System;

namespace LerArquivo.models;

public class LeituraArquivo
{
    public (bool Sucesso, string[] Linhas, int QuantidadeLinhas) LerArquivo(string caminho)
    {
        try
        {
            string[] linhas = File.ReadAllLines(caminho);
            return (true, linhas, linhas.Count());
        }
        catch (System.Exception)
        {
            return (false, new string[0], 0);
        }
    }
}
