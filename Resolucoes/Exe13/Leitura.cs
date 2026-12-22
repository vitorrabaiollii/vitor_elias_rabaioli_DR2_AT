using MeuProjeto.Resolucoes.Exe09;

namespace MeuProjeto.Resolucoes.Exe13;

public static class Leitura{
    public static string Texto(string mensagem){
        Console.Write(mensagem);
        string texto = Console.ReadLine();
        if (texto == null)
            throw new EndOfStreamException();
        while (string.IsNullOrWhiteSpace(texto)){
            Console.Write("Preencha esse campo: ");
            texto = Console.ReadLine();
            if (texto == null)
                throw new EndOfStreamException();
        }
        return texto.Trim();
}

    public static int Inteiro(string mensagem, int minimo, int maximo){
        while (true){
            string texto = Texto(mensagem);
            if (int.TryParse(texto, out int numero) && numero >= minimo && numero <= maximo)
                return numero;
            Console.WriteLine($"Digite um número de {minimo} até {maximo}.");
        }
}

    public static string Codigo(){
        while (true){
            string texto = Texto("Código (13 números): ");
            if (Validador.TryValidarCodigo(texto, out string codigo))
                return codigo;
            Console.WriteLine("O código precisa ter 13 números.");
        }
    }
}