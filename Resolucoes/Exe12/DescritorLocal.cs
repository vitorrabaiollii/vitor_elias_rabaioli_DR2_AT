using MeuProjeto.Resolucoes.Exe06;
using MeuProjeto.Resolucoes.Exe07;

namespace MeuProjeto.Resolucoes.Exe12;

public static class DescritorLocal{
    public static LocalServico Descrever(Servico servico){
        return servico switch{ServicoEstetica estetica => new LocalServico("Estética", $"Estação {estetica.EstacaoAtendimento}"),ServicoHospedagem hotel => new LocalServico("Hospedagem", $"Canil até {hotel.DataPrevistaSaida:dd/MM/yyyy HH:mm}"),_ => new LocalServico("Outro", "Local não informado")
        };
    }
}