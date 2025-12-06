using System; // Importa as funcionalidades básicas dentro do sistema
using System.Collections.Generic; // Necessário para usar listas

List<Tarefa> lista_de_tarefa = new List<Tarefa>();

bool rodando = true;

while (rodando)
{
    // O console.log do c#
    Console.Clear();
    Console.WriteLine("### APRENDENDO C# ###");
    Console.WriteLine("1. Adicionar Tarefa");
    Console.WriteLine("2. Listar Tarefa");
    Console.WriteLine("3. Concluir Tarefa");
    Console.WriteLine("4. Remover Tarefa");
    Console.WriteLine("5. Sair");
    Console.WriteLine("Escolha uma opção");

    // Entende o comando digitado pelo usuário
    string opcao_escolhida = Console.ReadLine();

    switch (opcao_escolhida)
    {
        case "1":
            AdicionarTarefa();
            break;
        case "2":
            ListarTarefas();
            Pausar();
            break;
        case "3":
            ConcluirTarefa();
            Pausar();
            break;
        case "4":
            RemoverTarefa();
            break;
        case "5":
            rodando = false;
            break;
        default:
            Console.WriteLine("Opção inválida!");
            Pausar();
            break;
    }
}

void AdicionarTarefa()
{
    Console.Write("Digite a descrição da tarefa: ");

    string descricao = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(descricao))
    {
        Console.Write("Descrição não pode estar vazia");
        Pausar();
        return;
    }

    Tarefa nova_tarefa = new Tarefa(descricao);

    lista_de_tarefa.Add(nova_tarefa);

    Console.WriteLine("Tarefa adicionada com sucesso");
    Pausar();
}

void ListarTarefas()
{
    Console.WriteLine("---- Lista de Tarefas ----");

    if (lista_de_tarefa.Count == 0)
    {
        Console.WriteLine("Nenhuma tarefa adiconada");

        return;
    }

    // Tô tão acostumada com foreach que tive dificuldade de fazer um for
    for (int i = 0; i < lista_de_tarefa.Count; i++)
    {
        var tarefa = lista_de_tarefa[i];

        string status = tarefa.Concluida ? "[X]" : "[ ]";

        Console.WriteLine($"{i + 1}. {status} {tarefa.Descricao}");
    }
}

void ConcluirTarefa()
{
    ListarTarefas();
    Console.Write("Digite o número da tarefa para concluir: ");
    
    // Tenta converter o texto digitado para número (int)
    // int.TryParse é seguro: se falhar, não quebra o programa
    if (int.TryParse(Console.ReadLine(), out int indice))
    {
        // Ajustamos o indice porque o usuário digita 1, mas o array começa em 0
        int indiceReal = indice - 1;

        if (indiceReal >= 0 && indiceReal < lista_de_tarefa.Count)
        {
            lista_de_tarefa[indiceReal].Concluida = true;
            Console.WriteLine("Tarefa concluída!");
        }
        else
        {
            Console.WriteLine("Número inválido.");
        }
    }
    else 
    {
        Console.WriteLine("Por favor, digite um número válido.");
    }
    Pausar();
}

void RemoverTarefa()
{
    ListarTarefas();
    Console.Write("Digite o número da tarefa para remover: ");

    if (int.TryParse(Console.ReadLine(), out int indice))
    {
        int indiceReal = indice - 1;

        if (indiceReal >= 0 && indiceReal < lista_de_tarefa.Count)
        {
            // RemoveAt remove pelo índice (splice do JS)
            lista_de_tarefa.RemoveAt(indiceReal);
            Console.WriteLine("Tarefa removida!");
        }
        else
        {
            Console.WriteLine("Número inválido.");
        }
    }
    Pausar();
}

// Uma função auxiliar só para esperar o usuário apertar Enter
void Pausar()
{
    Console.WriteLine("\nPressione Enter para continuar...");
    Console.ReadLine();
}

class Tarefa
{
    public string Descricao { get; set; }
    public bool Concluida { get; set; }
    //Construtor chamado toda vez que vamos adiconar uma new Tarefa
    public Tarefa(string descricao)
    {
        Descricao = descricao;
        Concluida = false;
    }
}