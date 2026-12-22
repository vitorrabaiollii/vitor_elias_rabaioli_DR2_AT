namespace MeuProjeto.Resolucoes.Exe02;

public class Exercicio02{
    public static void Executar(){
        int diaPrevisto = 10;
        int diaSaida = 13;
        int dias = diaSaida - diaPrevisto;
        bool atraso = dias > 0;

        Console.WriteLine($"Dias entre as datas: {dias}");
        Console.WriteLine($"Houve atraso: {atraso}");
    }
}