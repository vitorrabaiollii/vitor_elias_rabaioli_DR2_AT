using MeuProjeto.Resolucoes.Exe07;

namespace MeuProjeto.Resolucoes.Exe06;

public class Exercicio06{
    public static void Executar(){
        Servico servico = DadosExemplo.Criar()[0];
        Console.WriteLine(servico.ToString());
        int antes = servico.AnoCriacao;
        servico.AnoCriacao = DateTime.Now.Year + 1;
        Console.WriteLine($"Ano antes: {antes} | Após tentativa futura: {servico.AnoCriacao}");
    }
}