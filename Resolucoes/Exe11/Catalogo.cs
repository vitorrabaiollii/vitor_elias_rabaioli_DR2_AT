using MeuProjeto.Resolucoes.Exe06;

namespace MeuProjeto.Resolucoes.Exe11;

public class Catalogo{
    public List<Servico> Servicos { get; } = new List<Servico>();

    public Catalogo(){
    }

    public Catalogo(List<Servico> lista){
        foreach (Servico servico in lista)
            Adicionar(servico);
        ValidarReservas();
    }

    public void Adicionar(Servico servico){
        if (Localizar(servico.CodigoServico) != null)
            throw new ArgumentException("Já existe um serviço com esse código.");
        servico.Agenda = Servicos;
        Servicos.Add(servico);
    }

    public Servico Localizar(string codigo){

        foreach (Servico servico in Servicos){
        if (servico.CodigoServico == codigo)
                return servico;
      }
        return null;
    }

    public ResultadoDisponibilidade Buscar(string codigo){
        Servico servico = Localizar(codigo);
        if (servico == null)
            return null;
      return new ResultadoDisponibilidade(servico.CodigoServico, servico.Nome,servico.Estado, servico.PodeAgendar(), servico.DescreverDisponibilidade());
}

    public Dictionary<string, List<Servico>> Agrupar(){    
    Dictionary<string, List<Servico>> grupos = new Dictionary<string, List<Servico>>(StringComparer.OrdinalIgnoreCase);
        foreach (Servico servico in Servicos)        {
            if (!grupos.ContainsKey(servico.Categoria))grupos[servico.Categoria] = new List<Servico>();
            grupos[servico.Categoria].Add(servico);
}
        return grupos;
    }

    internal void ValidarReservas(){
        foreach (Servico servico in Servicos){
            if (servico.Estado != "Disponível" && servico.Estado != "Reservado" && servico.Estado != "Em Atendimento")throw new ArgumentException("O arquivo contém um estado desconhecido.");
            if (servico.Estado != "Disponível")
                servico.ValidarOcupacao();
        }
    }
}