namespace MeuProjeto.Resolucoes.Exe09;

public static class Validador
{
    public static bool TryValidarCodigo(string entrada, out string codigo){
        codigo = "";
        if (string.IsNullOrWhiteSpace(entrada))
         return false;
        string texto = entrada.Trim();
        if (texto.Length != 13)
          return false;
        foreach (char numero in texto){
            if (numero < '0' || numero > '9')
              return false;
        }
        codigo = texto;
        return true;
    }
}