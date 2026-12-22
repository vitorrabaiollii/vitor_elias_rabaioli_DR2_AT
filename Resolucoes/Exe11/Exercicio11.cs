using MeuProjeto.Resolucoes.Exe07;

namespace MeuProjeto.Resolucoes.Exe11;

public class Exercicio11{
    public static void Executar(){
        Catalogo catalogo = new Catalogo(DadosExemplo.Criar());
        Consultas.MostrarGrupos(catalogo);
        string pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "arquivos");
        Directory.CreateDirectory(pasta);
        string caminho = Path.Combine(pasta, "exercicio11.json");
        ArquivoServicos.Salvar(catalogo.Servicos, caminho);
        Catalogo carregado = ArquivoServicos.Carregar(caminho);
        Console.WriteLine($"JSON gravado e recarregado: {carregado.Servicos.Count} serviços.");
        Console.WriteLine($"Arquivo: {caminho}");
        Console.WriteLine(Mensagens.Descrever(carregado.Buscar("1234567890123")));
        Consultas.FiltrarOrdenar(carregado.Servicos, "Estética");
    }
}