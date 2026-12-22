using MeuProjeto.Resolucoes.Exe06;

namespace MeuProjeto.Resolucoes.Exe07;

public class ServicoEstetica : Servico{
    public string EstacaoAtendimento { get; }
    public DateTime Horario { get; }

    public ServicoEstetica(string nome, string categoria, int anoCriacao,string codigoServico, string estacaoAtendimento, DateTime horario): base(nome, categoria, anoCriacao, codigoServico){
        EstacaoAtendimento = estacaoAtendimento.Trim().ToUpper();
        Horario = horario;
    }

    protected override bool TemVaga(){
        foreach (Servico item in Agenda){
            if (item is ServicoEstetica outro && outro != this){
                if (outro.EstacaoAtendimento == EstacaoAtendimento&& outro.Horario == Horario && outro.Estado != "Disponível")
                    return false;
         }
        }
        return true;
    }

    public override bool PodeAgendar(){
        return Estado == "Disponível" && Horario > DateTime.Now && TemVaga();
 }

    public override string DescreverDisponibilidade(){
        if (Estado != "Disponível")
            return $"{Estado} na estação {EstacaoAtendimento}";
        if (Horario <= DateTime.Now)
            return "O horário já passou.";
        if (!TemVaga())
        return "A estação está ocupada nesse horário.";
        return $"Disponível em {EstacaoAtendimento}, {Horario:dd/MM/yyyy HH:mm}";
    }
}