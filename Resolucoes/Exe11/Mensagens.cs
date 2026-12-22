namespace MeuProjeto.Resolucoes.Exe11;

public static class Mensagens{
    public static string Descrever(ResultadoDisponibilidade resultado){
        return resultado switch{null => "Serviço não encontrado.",{ Estado: "Reservado" } => $"{resultado.Nome}: Reservado.",{ Estado: "Em Atendimento" } => $"{resultado.Nome}: Em Atendimento.",{ Estado: "Disponível", PodeAgendar: true } => $"{resultado.Nome}: Disponível para agendar. {resultado.Detalhe}",{ Estado: "Disponível", PodeAgendar: false } => $"{resultado.Nome}: {resultado.Detalhe}",_ => "Estado desconhecido."
        };
    }
}