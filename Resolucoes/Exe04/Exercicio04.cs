namespace MeuProjeto.Resolucoes.Exe04;

public class Exercicio04{
    public static void Executar(){
        Console.WriteLine(
            "Nome;Categoria;Ano;Código (linha vazia encerra)"
        );

        string linha = Console.ReadLine();

        while (!string.IsNullOrWhiteSpace(linha)){
            string[] dados = linha.Split(';');

            if (dados.Length < 4){
                Console.WriteLine(
             "Erro: faltam campos. Informe os quatro atributos."         
      );
            }
            else if (dados.Length > 4){
                Console.WriteLine(
                "Erro: informe somente quatro campos separados por ponto e vírgula."
            );
            }
            else{
                Console.WriteLine(
            $"Serviço: {dados[0].Trim()} | Categoria: {dados[1].Trim()} | Ano: {dados[2].Trim()} | Código: {dados[3].Trim()}"
                );
            }

            linha = Console.ReadLine();
        }
    }
}