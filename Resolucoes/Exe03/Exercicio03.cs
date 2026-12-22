namespace MeuProjeto.Resolucoes.Exe03;

public class Exercicio03{
    public static void Executar(){
        double diaria = 5.0;

        Console.Write("Informe os dias de atraso (-1 para sair): ");
        int dias = int.Parse(Console.ReadLine());

        while (dias != -1){
            Console.Write("Quantos atrasos o tutor já teve? ");
            int anteriores = int.Parse(Console.ReadLine());

            double total = dias * diaria;
            string status;

            if (anteriores >= 2){
                total = total * 2;
            }

            if (dias > 0){
                if (anteriores >= 2){
                    status = "suspenso";
                }
                else{
                    status = "em alerta";
                }
            }
            else{
                status = "regular";
            }

            Console.WriteLine($"Penalidade do tutor: R$ {total:F2}");
            Console.WriteLine($"Situação: {status}");
            Console.WriteLine();

            Console.Write("Dias de atraso do próximo tutor (-1 para sair): ");
            dias = int.Parse(Console.ReadLine());
}

        Console.WriteLine("Cálculos encerrados.");
    }
}