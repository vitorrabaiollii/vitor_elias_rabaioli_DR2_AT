using System.Text.Json;
using MeuProjeto.Resolucoes.Exe06;
using MeuProjeto.Resolucoes.Exe07;
using MeuProjeto.Resolucoes.Exe09;
using MeuProjeto.Resolucoes.Exe11;

namespace MeuProjeto.Resolucoes.Exe13;

public class MenuPetShop{
    private Catalogo catalogo = new Catalogo();
    private string caminho;
    public event EventHandler<ItemProcessadoEventArgs> ItemProcessado;

    public MenuPetShop(string caminho){
        this.caminho = caminho;
    }

    public void Executar(){
        try{
            while (true){
                Console.WriteLine("\nREDE DE PET SHOPS");
                Console.WriteLine("1 - Atendente | 2 - Tutor | 0 - Sair");
                int perfil = Leitura.Inteiro("Escolha: ", 0, 2);
                if (perfil == 0)
                    break;
                AbrirMenu(perfil == 1);
     }
        }
        catch (EndOfStreamException){
            Console.WriteLine("Entrada encerrada.");
        }
        Console.WriteLine("Até logo! Use Salvar antes de sair para guardar as alterações.");
}

    private void AbrirMenu(bool atendente){
        while (true){
            Console.WriteLine(atendente ? "\nATENDENTE" : "\nTUTOR");
            if (atendente){
                Console.WriteLine("1 - Cadastrar estética");
                Console.WriteLine("2 - Cadastrar hospedagem");
            
    }
            Console.WriteLine("3 - Listar | 4 - Agendar | 5 - Buscar");
            if (atendente)
                Console.WriteLine("6 - Salvar | 7 - Carregar");
            Console.WriteLine("8 - Categorias");
            if (atendente)
                Console.WriteLine("9 - Iniciar atendimento | 10 - Encerrar ou liberar reserva");
            Console.WriteLine("11 - Filtrar categoria por ano | 0 - Voltar");

            int opcao = Leitura.Inteiro("Opção: ", 0, 11);
            if (opcao == 0)
                return;
            if (!atendente && (opcao == 1 || opcao == 2 || opcao == 6 || opcao == 7 || opcao == 9 || opcao == 10)){
                Console.WriteLine("Essa opção é somente para o atendente.");
                continue;
            }

        try{
            switch (opcao){
                case 1: Cadastrar(true); break;
                case 2: Cadastrar(false); break;
                case 3: Listar(); break;
                case 4: Agendar(Leitura.Codigo()); break;
                case 5: Console.WriteLine(Mensagens.Descrever(catalogo.Buscar(Leitura.Codigo()))); break;
                case 6:
                    ArquivoServicos.Salvar(catalogo.Servicos, caminho);
                    Console.WriteLine("Dados salvos.");
                    break;
                case 7:
                    string resposta = Leitura.Texto("Substituir os dados atuais pelos do arquivo? S/N: ");
                    if (resposta.ToUpper() == "S"){
                        catalogo = ArquivoServicos.Carregar(caminho);
                        Console.WriteLine($"{catalogo.Servicos.Count} serviços carregados.");
                    }
                    break;
                case 8: Consultas.MostrarGrupos(catalogo); break;
                case 9: AlterarAtendimento(true); break;
                case 10: AlterarAtendimento(false); break;
                case 11: Consultas.FiltrarOrdenar(catalogo.Servicos, Leitura.Texto("Categoria: ")); break;
                }
            }
            catch (ArgumentException erro) { Console.WriteLine(erro.Message); }
            catch (InvalidOperationException erro) { Console.WriteLine(erro.Message); }
            catch (IOException erro) { Console.WriteLine($"Erro ao acessar o arquivo: {erro.Message}"); }
            catch (JsonException erro) { Console.WriteLine($"Erro no JSON: {erro.Message}"); }
            catch (UnauthorizedAccessException erro) { Console.WriteLine($"Sem permissão: {erro.Message}"); }
        }
    }

    private void Cadastrar(bool estetica){
        string nome = Leitura.Texto("Nome: ");
        string categoria = Leitura.Texto("Categoria: ");
        int ano = Leitura.Inteiro("Ano: ", 1, DateTime.Now.Year);
        string codigo = Leitura.Codigo();
        if (catalogo.Localizar(codigo) != null)
            throw new ArgumentException("Esse código já está cadastrado.");

        if (estetica){
            string estacao = Leitura.Texto("Estação (ex.: A-01): ");
            int dias = Leitura.Inteiro("Daqui a quantos dias? ", 0, 365);
            int hora = Leitura.Inteiro("Hora do atendimento (0 a 23): ", 0, 23);
            DateTime horario = DateTime.Today.AddDays(dias).AddHours(hora);
            if (horario <= DateTime.Now)
                throw new ArgumentException("Escolha um horário que ainda não passou.");
            catalogo.Adicionar(new ServicoEstetica(nome, categoria, ano, codigo, estacao, horario));}
        else{
            int dias = Leitura.Inteiro("Saída daqui a quantos dias? ", 1, 365);
            DateTime saida = DateTime.Now.AddDays(dias);
            catalogo.Adicionar(new ServicoHospedagem(nome, categoria, ano, codigo, saida));
        }
        Console.WriteLine("Serviço cadastrado!");
    }

    private void Listar(){
        if (catalogo.Servicos.Count == 0)
            Console.WriteLine("Nenhum serviço cadastrado.");
        foreach (Servico servico in catalogo.Servicos){
            Console.WriteLine(servico);
            Console.WriteLine(servico.DescreverDisponibilidade());
        }
    }

    public bool Agendar(string codigo){
        Servico servico = catalogo.Localizar(codigo);
        if (servico == null){
            Console.WriteLine("Serviço não encontrado.");
            return false;
        }
        if (!FluxoAgendamento.TentarAgendar(servico))
            return false;
        ItemProcessado?.Invoke(this, new ItemProcessadoEventArgs(servico, DateTime.Now));
        return true;
    }

    private void AlterarAtendimento(bool iniciar){
        Servico servico = catalogo.Localizar(Leitura.Codigo());
        if (servico == null){
            Console.WriteLine("Serviço não encontrado.");
            return;
}
        if (iniciar)
            servico.IniciarAtendimento();
        else
            servico.EncerrarAtendimento();
        Console.WriteLine($"Situação: {servico.Estado}");
}
}