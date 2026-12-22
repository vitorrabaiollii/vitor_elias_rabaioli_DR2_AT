using MeuProjeto.Resolucoes.Exe06;
using MeuProjeto.Resolucoes.Exe07;

namespace MeuProjeto.Resolucoes.Exe09;

public class Exercicio09
{
    public static void Executar(){
        Servico servico = DadosExemplo.Criar()[0];
        FluxoAgendamento.TentarAgendar(servico);
        FluxoAgendamento.TentarAgendar(servico);
        Console.Write("Código para validar: ");
        if (Validador.TryValidarCodigo(Console.ReadLine(), out string codigo))
            Console.WriteLine($"Código válido: {codigo}");
        else
            Console.WriteLine("Código inválido: digite exatamente 13 números.");
        Console.WriteLine("O programa continuou normalmente.");
    }
}