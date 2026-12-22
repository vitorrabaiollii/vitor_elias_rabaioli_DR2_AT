using MeuProjeto.Resolucoes.Exe06;

namespace MeuProjeto.Resolucoes.Exe07;

public static class DadosExemplo{
    public static List<Servico> Criar(){
        DateTime dia = DateTime.Today.AddDays(2).AddHours(9);
        return new List<Servico>{
            new ServicoEstetica("Banho completo", "Estética", 2024, "1234567890123", "A-01", dia),
            new ServicoEstetica("Tosa higiênica", "Estética", 2023, "1234567890124", "A-02", dia),
            new ServicoHospedagem("Hotel diário", "Hospedagem", 2025, "1234567890125", dia.AddDays(3)),
            new ServicoHospedagem("Hotel vencido", "Hospedagem", 2024, "1234567890126", dia.AddDays(-4))
        };
    }
}