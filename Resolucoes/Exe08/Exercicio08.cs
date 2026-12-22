using MeuProjeto.Resolucoes.Exe06;
using MeuProjeto.Resolucoes.Exe07;
using MeuProjeto.Resolucoes.Exe11;

namespace MeuProjeto.Resolucoes.Exe08;

public class Exercicio08
{
    public static void Executar(){
        List<Servico> lista = DadosExemplo.Criar();
        Catalogo catalogo = new Catalogo(lista);
        lista[0].Agendar();
        Coordenador coordenador = new Coordenador();
        coordenador.NotificarIndisponibilidade += MostrarAviso;
        coordenador.Conferir(catalogo.Servicos);
    }

    public static void MostrarAviso(Servico servico){
        Console.WriteLine($"AVISO: {servico.CodigoServico} indisponível.");
    }
}