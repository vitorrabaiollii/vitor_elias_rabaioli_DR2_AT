using System.Text.Json;
using MeuProjeto.Resolucoes.Exe06;
using MeuProjeto.Resolucoes.Exe07;

namespace MeuProjeto.Resolucoes.Exe11;

public static class ArquivoServicos{
    public static void Salvar(List<Servico> lista, string caminho){
        DadosPetShop dados = new DadosPetShop();
        foreach (Servico servico in lista){
            if (servico is ServicoEstetica estetica)
                dados.Estetica.Add(estetica);
            else if (servico is ServicoHospedagem hotel)
                dados.Hospedagem.Add(hotel);
            else
                throw new ArgumentException("Tipo de serviço não reconhecido para gravação.");                
}
        JsonSerializerOptions opcoes = new JsonSerializerOptions { WriteIndented = true };
        using (FileStream stream = File.Create(caminho)){
            JsonSerializer.Serialize(stream, dados, opcoes);
        }
    }

    public static Catalogo Carregar(string caminho){
        using (FileStream stream = File.OpenRead(caminho)){
            DadosPetShop dados = JsonSerializer.Deserialize<DadosPetShop>(stream);
            if (dados == null || dados.Estetica == null || dados.Hospedagem == null)
                throw new ArgumentException("O arquivo não contém um catálogo válido.");
            List<Servico> lista = new List<Servico>();
            lista.AddRange(dados.Estetica);
            lista.AddRange(dados.Hospedagem);
            foreach (Servico servico in lista){
                if (servico == null)
                    throw new ArgumentException("O arquivo contém um serviço vazio.");
            }
            return new Catalogo(lista);
        }
    }
}