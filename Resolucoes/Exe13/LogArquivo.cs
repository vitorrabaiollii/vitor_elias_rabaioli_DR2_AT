namespace MeuProjeto.Resolucoes.Exe13;

public class LogArquivo{
    private string caminho;

    public LogArquivo(string caminho){
        this.caminho = caminho;
    }

    public void Registrar(object origem, ItemProcessadoEventArgs dados){
        try{
            using (StreamWriter arquivo = new StreamWriter(caminho, true)){
                arquivo.WriteLine($"{dados.Timestamp:yyyy-MM-dd HH:mm:ss} | Agendado | {dados.Item.CodigoServico} | {dados.Item.Nome}");
            }
            Console.WriteLine("Log: agendamento gravado.");}
        catch (IOException erro){
            Console.WriteLine($"Não foi possível gravar o log: {erro.Message}");
        }
        catch (UnauthorizedAccessException erro){
            Console.WriteLine($"Sem permissão para gravar o log: {erro.Message}");
    }
}
}