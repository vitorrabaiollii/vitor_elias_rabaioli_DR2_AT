namespace MeuProjeto.Resolucoes.Exe11;
public record ResultadoDisponibilidade(
    string Codigo, string Nome, string Estado, bool PodeAgendar, string Detalhe);