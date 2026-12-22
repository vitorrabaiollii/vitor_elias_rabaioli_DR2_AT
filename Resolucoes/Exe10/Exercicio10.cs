namespace MeuProjeto.Resolucoes.Exe10;

public class Exercicio10{
    public static void Executar(){
        string[,] mapa = new string[2, 3];
        mapa[0, 0] = "1234567890123";
        mapa[0, 1] = "1234567890124";
        mapa[1, 2] = "1234567890127";

        for (int c = 0; c < mapa.GetLength(0); c++){
            for (int p = 0; p < mapa.GetLength(1); p++)
              Console.Write($"[{mapa[c, p] ?? "vazio"}] ");
            Console.WriteLine();
        }
    
        MostrarBusca(mapa, "1234567890127");
    
    
        MostrarBusca(mapa, "9999999999999");
    }

    private static void MostrarBusca(string[,] mapa, string codigo){
        var local = MapaEstacoes.Buscar(mapa, codigo);
     if (local.corredor == -1)
           Console.WriteLine($"Código {codigo}: não encontrado.");
        else
     Console.WriteLine($"Código {codigo}: corredor {local.corredor + 1}, posição {local.posicao + 1}.");
    }
}