using MeuProjeto.Resolucoes.Exe07;

namespace MeuProjeto.Resolucoes.Exe09;

public static class FluxoAgendamento
{
    public static bool TentarAgendar(IAgendavel item){
        try{
            item.Agendar();
            Console.WriteLine("Agendamento confirmado.");
            return true;
        }
        catch (AtendimentoJaAgendadoException erro){
            Console.WriteLine($"Não foi possível agendar: {erro.Message}");
            return false;
        }
        catch (InvalidOperationException erro){
            Console.WriteLine($"Não foi possível agendar: {erro.Message}");
            return false;
        }
        finally
        {
            Console.WriteLine("Tentativa finalizada.");
        }
    }
}