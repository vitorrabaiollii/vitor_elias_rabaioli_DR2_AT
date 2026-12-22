using MeuProjeto.Resolucoes.Exe06;

namespace MeuProjeto.Resolucoes.Exe11;

public static class Consultas
{
    public static void MostrarGrupos(Catalogo catalogo){
        Dictionary<string, List<Servico>> grupos = catalogo.Agrupar();
     int maior = 0;
        List<string> categorias = new List<string>();
        foreach (var grupo in grupos){
            Console.WriteLine($"{grupo.Key}: {grupo.Value.Count} serviço(s)");
            foreach (Servico servico in grupo.Value)
             Console.WriteLine($"  - {servico.Nome}");
            if (grupo.Value.Count > maior){
                maior = grupo.Value.Count;
                categorias.Clear();
    }
            if (grupo.Value.Count == maior)
                categorias.Add(grupo.Key);
        }
        if (maior == 0)
            Console.WriteLine("Catálogo vazio.");
        else
            Console.WriteLine($"Maior quantidade ({maior}): {string.Join(", ", categorias)}");
    }

    public static void FiltrarOrdenar(List<Servico> lista, string categoria){
        Func<Servico, bool> filtro = s => s.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase);
        Action<Servico> mostrar = s => Console.WriteLine($"{s.AnoCriacao} - {s.Nome} ({s.CodigoServico})");
        List<Servico> filtrados = lista.FindAll(s => filtro(s));
        filtrados.Sort((a, b) => a.AnoCriacao.CompareTo(b.AnoCriacao));
        foreach (Servico servico in filtrados)
            mostrar(servico);
    }
}