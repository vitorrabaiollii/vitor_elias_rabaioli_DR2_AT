namespace MeuProjeto.Resolucoes.Exe13;

public class ContadorDia{
    private DateTime dia = DateTime.Today;
    public int Total { get; private set; }

    public void Contar(object origem, ItemProcessadoEventArgs dados){
        if (dados.Timestamp.Date != dia){
            dia = dados.Timestamp.Date;
            Total = 0;
     }
        Total++;
        Console.WriteLine($"Contador: {Total} agendamento(s) hoje nesta execução.");
    }
}