namespace MeuProjeto.Resolucoes.Exe05;

public class Exercicio05{
    public static void Executar(){
        Console.WriteLine("Digite Nome;Categoria;Ano;Código. Linha vazia encerra.");
        string linha = Console.ReadLine();
        while (!string.IsNullOrWhiteSpace(linha)){
            if (linha.Split(';').Length != 4)
                Console.WriteLine("Erro: informe os quatro campos separados por ponto e vírgula.");
            else{
                var dados = ParsearLinha(linha);
                Console.WriteLine(FormatarResumo(dados.nome, dados.categoria, dados.ano, dados.codigo));
                Console.WriteLine(FormatarResumo(dados.nome, dados.categoria, dados.ano, dados.codigo, false));}
            linha = Console.ReadLine();
        }
    }

    public static (string nome, string categoria, string ano, string codigo) ParsearLinha(string linha){
        string[] partes = linha.Split(';');
        return (partes[0].Trim(), partes[1].Trim(), partes[2].Trim(), partes[3].Trim());
    }

    public static string FormatarResumo(string nome, string categoria, string ano, string codigo){
        return FormatarResumo(nome, categoria, ano, codigo, true);
    }

    public static string FormatarResumo(string nome, string categoria, string ano, string codigo, bool mostrarCodigo){
        string texto = $"Serviço: {nome} | Categoria: {categoria} | Ano: {ano}";
        if (mostrarCodigo)
            texto += $" | Código: {codigo}";
        return texto;
    }
}