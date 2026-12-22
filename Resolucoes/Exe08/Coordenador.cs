using MeuProjeto.Resolucoes.Exe06;

namespace MeuProjeto.Resolucoes.Exe08;

public class Coordenador{
    public event Action<Servico> NotificarIndisponibilidade;

    public void Conferir(List<Servico> lista){
        
        foreach (Servico servico in lista){
            bool livre = servico.PodeAgendar();
            Console.WriteLine($"{servico.Nome}: {servico.DescreverDisponibilidade()}");
            if (!livre)
                NotificarIndisponibilidade?.Invoke(servico);
        }
    }
}