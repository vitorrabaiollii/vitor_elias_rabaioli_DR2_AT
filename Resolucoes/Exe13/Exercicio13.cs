namespace MeuProjeto.Resolucoes.Exe13;

public class Exercicio13{
    public static void Executar(){
        string pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "arquivos");
        Directory.CreateDirectory(pasta);
        string caminho = Path.Combine(pasta, "petshop.json");
        if (!File.Exists(caminho)){
            string exemplo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dados", "petshop.json");
            if (File.Exists(exemplo))
                File.Copy(exemplo, caminho);}
        MenuPetShop menu = new MenuPetShop(caminho);
        LogArquivo log = new LogArquivo(Path.Combine(pasta, "agendamentos.log"));
        ContadorDia contador = new ContadorDia();
        menu.ItemProcessado += log.Registrar;
        menu.ItemProcessado += contador.Contar;
        Console.WriteLine($"Arquivo de dados: {caminho}");
        Console.WriteLine("Para usar os exemplos, entre como atendente e escolha 7 - Carregar JSON.");
        menu.Executar();
        Console.WriteLine($"Agendamentos do dia nesta execução: {contador.Total}");
    }
}