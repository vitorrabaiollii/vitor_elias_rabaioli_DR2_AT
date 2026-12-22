using MeuProjeto.Resolucoes.Exe06;

namespace MeuProjeto.Resolucoes.Exe07;

public class Exercicio07
{
    public static void Executar(){
        List<Servico> lista = DadosExemplo.Criar();
        MostrarComIs(lista[0]);
        MostrarComAs(lista[0]);
        MostrarComIs(lista[2]);
        MostrarComAs(lista[2]);
    }

    public static void MostrarComIs(Servico servico){
        if (servico is ServicoEstetica estetica)
            Console.WriteLine($"Estação com is: {estetica.EstacaoAtendimento}");
        else
        Console.WriteLine("Esse serviço não possui estação de estética.");
    }

    public static void MostrarComAs(Servico servico){
        ServicoEstetica estetica = servico as ServicoEstetica;
        if (estetica != null)
        Console.WriteLine($"Estação com as: {estetica.EstacaoAtendimento}");
        else
            Console.WriteLine("Esse serviço não possui estação de estética.");
    }
}