using MeuProjeto.Resolucoes.Exe06;

namespace MeuProjeto.Resolucoes.Exe13;

public class ItemProcessadoEventArgs : EventArgs{
    public Servico Item { get; }
    public DateTime Timestamp { get; }

    public ItemProcessadoEventArgs(Servico item, DateTime timestamp){
        Item = item;
        Timestamp = timestamp;
    }
}