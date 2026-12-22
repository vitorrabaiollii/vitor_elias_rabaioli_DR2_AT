namespace MeuProjeto.Resolucoes.Exe10;

public static class MapaEstacoes{
    public static (int corredor, int posicao) Buscar(string[,] mapa, string codigo)
    {
        for (int c = 0; c < mapa.GetLength(0); c++){
            for (int p = 0; p < mapa.GetLength(1); p++){
              if (!string.IsNullOrEmpty(mapa[c, p]) && mapa[c, p] == codigo)
                    return (c, p);
        }
        }
        return (-1, -1);
    }
}