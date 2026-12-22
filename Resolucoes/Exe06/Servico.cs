using System.Text.Json.Serialization;
using MeuProjeto.Resolucoes.Exe07;
using MeuProjeto.Resolucoes.Exe09;

namespace MeuProjeto.Resolucoes.Exe06;

public abstract class Servico : IAgendavel
{
    private string nome;
    private string categoria;
    private int ano;
    private string codigo;

    public string Nome{
        get { return nome; }
        set { nome = value; }
    }

    public string Categoria{
        get { return categoria; }
        set { categoria = value; }
    }

    public int AnoCriacao{
        get { return ano; }
        set{
            if (value > 0 && value <= DateTime.Now.Year)
                ano = value;
        }
    }

    public string CodigoServico{
        get { return codigo; }
    }

    [JsonInclude]
    public string Estado { get; private set; } = "Disponível";

    internal List<Servico> Agenda { get; set; } = new List<Servico>();

    protected Servico(string nome, string categoria, int anoCriacao, string codigoServico){
        Nome = nome;
        Categoria = categoria;
        AnoCriacao = anoCriacao;
        if (!Validador.TryValidarCodigo(codigoServico, out string valido))
            throw new ArgumentException("O código precisa ter 13 números.");
        codigo = valido;
    }

    public abstract bool PodeAgendar();
    public abstract string DescreverDisponibilidade();
    protected abstract bool TemVaga();

    public void Agendar(){
        if (Estado != "Disponível" || !TemVaga())
            throw new AtendimentoJaAgendadoException("A estação ou vaga já está ocupada.");
        if (!PodeAgendar())
            throw new InvalidOperationException("A data ou o horário já passou.");
        Estado = "Reservado";
    }

    public void IniciarAtendimento(){
        if (Estado != "Reservado")
            throw new InvalidOperationException("Primeiro faça o agendamento.");
        Estado = "Em Atendimento";
    }

    public void EncerrarAtendimento(){
        if (Estado == "Disponível")
            throw new InvalidOperationException("Esse serviço não está ocupado.");
        Estado = "Disponível";
    }

    internal void ValidarOcupacao(){
        if (!TemVaga())
            throw new ArgumentException("O arquivo contém reservas para uma estação ou um canil já cheio.");
    }

    public override string ToString(){
        return $"{Nome} | {Categoria} | Ano: {AnoCriacao} | Código: {CodigoServico} | {Estado}";
    }
}