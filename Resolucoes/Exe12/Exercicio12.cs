using MeuProjeto.Resolucoes.Exe06;
using MeuProjeto.Resolucoes.Exe07;
using MeuProjeto.Resolucoes.Exe09;

namespace MeuProjeto.Resolucoes.Exe12;

public class Exercicio12{
    public static void Executar(){
        foreach (Servico servico in DadosExemplo.Criar()){
            LocalServico local = DescritorLocal.Descrever(servico);
            Console.WriteLine($"{servico.Nome}: {local.Descricao}");
        }
        Servico item = DadosExemplo.Criar()[0];
        FluxoAgendamento.TentarAgendar(item);
        FluxoAgendamento.TentarAgendar(item);
        Console.WriteLine("O fluxo usa IAgendavel e não verifica o subtipo para agendar.");
    }
}