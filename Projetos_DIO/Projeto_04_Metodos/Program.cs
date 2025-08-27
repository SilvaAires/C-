// See https://aka.ms/new-console-template for more information
using Projeto_04_Metodos.Models;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Runtime.InteropServices;

try
{
    Console.WriteLine("Bem-vindo ao Projeto 04 - Métodos!");
    Venda venda = new Venda(1, "Notebook", 2500.00m);
    Venda venda2 = new Venda();
    venda2.Id = 2;
    venda2.Produto = "Smartphone";
    venda2.Valor = 1500.00m;
    List<Venda> vendas = new List<Venda>();
    vendas.Add(venda);
    vendas.Add(venda2);

    //converte em json a list
    string jsonVendas = JsonConvert.SerializeObject(vendas, Formatting.Indented);
    //salva em um arquivo
    File.WriteAllText("vendas.json", jsonVendas);

    string contArq = File.ReadAllText("vendas.json");
    List<Venda> vendasFromFile = JsonConvert.DeserializeObject<List<Venda>>(contArq) ?? new List<Venda>();
    foreach (var v in vendasFromFile)
    {
        Console.WriteLine(v.ToString());
    }
    

    /*Console.WriteLine(venda.ToString());
    Console.WriteLine(venda2.ToString());
    string jsonVenda = JsonConvert.SerializeObject(venda, Formatting.Indented);
    File.WriteAllText("venda.json", jsonVenda);
    Console.WriteLine("Venda serializada para JSON e salva em venda.json");
    string jsonVenda2 = JsonConvert.SerializeObject(venda2, Formatting.Indented);
    File.AppendAllText("venda.json", jsonVenda2);
    Console.WriteLine("Venda2 serializada para JSON e salva em venda2.json");
    Console.WriteLine(jsonVenda);
    Console.WriteLine(jsonVenda2);*/

    /*Pessoa pessoa = new Pessoa();
    pessoa.Nome = "João";
    pessoa.Idade = 30;
    Console.WriteLine(pessoa.ToString());

    string[] linhas = File.ReadAllLines("dados.txt");
    foreach (var linha in linhas)
    {
        Console.WriteLine(linha);
    }

    Queue<string> fila = new Queue<string>();
    fila.Enqueue("Primeiro");
    fila.Enqueue("Segundo");
    fila.Enqueue("Terceiro");
    foreach (var item in fila)
    {
        Console.WriteLine(item);
        //escreve no arquivo
        File.AppendAllText("dados.txt", item + Environment.NewLine);
    }
    //Lê o arquivo
    foreach (var linha in File.ReadAllLines("dados.txt"))
    {
        Console.WriteLine(linha);
    }
    Console.WriteLine("Fila após remoção:");
    Pessoa aluno1 = new Pessoa("Maria", 25);
    Pessoa aluno2 = new Pessoa("José", 22);
    Pessoa aluno3 = new Pessoa("Ana", 28);
    Curso curso = new Curso();
    curso.Nome = "Curso de Programação";
    curso.CargaHoraria = 40;
    curso.AdicionarAluno(aluno1);
    curso.AdicionarAluno(aluno2);
    curso.AdicionarAluno(aluno3);
    Console.WriteLine($"Curso: {curso.Nome}, Carga Horária: {curso.CargaHoraria} horas");
    Console.WriteLine($"Total de Alunos: {curso.ObterTotalAlunos()}");
    foreach (var aluno in curso.ListarAlunos())
    {
        Console.WriteLine(aluno.ToString());
    }
    foreach(var aluno in curso.ListarAlunos())
    {
        File.AppendAllText("dados.txt", aluno.ToString() + Environment.NewLine);
    }
    curso.RemoverAluno(aluno2);
    Console.WriteLine("Alunos após remoção:");
    foreach (var aluno in curso.ListarAlunos())
    {
        Console.WriteLine(aluno.ToString());
    }
    Console.WriteLine("Alunos removidos:");
    foreach (var aluno in curso.AlunosRemovidosHist(aluno2))
    {
        Console.WriteLine(aluno.ToString());
    }*/
}
catch (Exception ex)
{
    Console.WriteLine($"Ocorreu um erro: {ex.Message}");
}

