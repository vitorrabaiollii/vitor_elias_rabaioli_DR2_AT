using MeuProjeto.Resolucoes.Exe06;

namespace MeuProjeto.Resolucoes.Exe07;

public class ServicoHospedagem : Servico{
    public const int Capacidade = 3;
    public DateTime DataPrevistaSaida { get; }

    public ServicoHospedagem(string nome, string categoria, int anoCriacao,string codigoServico, DateTime dataPrevistaSaida): base(nome, categoria, anoCriacao, codigoServico){
        DataPrevistaSaida = dataPrevistaSaida;
    }

    protected override bool TemVaga(){
        int ocupadas = 0;
        foreach (Servico item in Agenda){
            if (item is ServicoHospedagem outro && outro != this){
                if (outro.Estado != "Disponível")
                ocupadas++;
            }
        }
    return ocupadas < Capacidade;
    }

    public override bool PodeAgendar(){
        return Estado == "Disponível" && DataPrevistaSaida > DateTime.Now && TemVaga();
    }

    public override string DescreverDisponibilidade(){
        if (Estado != "Disponível")
            return $"{Estado} até {DataPrevistaSaida:dd/MM/yyyy}";
        if (DataPrevistaSaida <= DateTime.Now)
            return "A data de saída já passou.";
        if (!TemVaga())
         return "O canil está cheio.";
        return $"Disponível até {DataPrevistaSaida:dd/MM/yyyy}";
    }
}