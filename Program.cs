using Senai_28._05._2026;

//1
// LerValores lerValor = new LerValores();

// lerValor.LerCemValores();

//2
// Alunos aluno = new Alunos();

// aluno.Nota1=5;
// aluno.Nota2=6;
// aluno.Nota3=7;

// aluno.Media(aluno.Nota1,aluno.Nota2,aluno.Nota3);

//3
// Divisor divisor = new Divisor();

// divisor.Nota1=3;
// divisor.Nota2=40;

// divisor.Dividir(divisor.Nota1,divisor.Nota2);


//1 PRIMEIRA DO 28.05
// Carro carro = new Carro();

// carro.VelocidadeAtual=50;

// carro.Acelerar(15);
// carro.Freiar(15);
// carro.Buzinar();

// Moto moto = new Moto();


// moto.VelocidadeAtual=50;

// moto.Acelerar(15);
// moto.Freiar(15);
// moto.Buzinar();

EntradaDeVeiculos entradaDeVeiculos = new EntradaDeVeiculos();
SaidaDoVeiculo saidaDoVeiculo = new SaidaDoVeiculo();
ListarVeiculos listarVeiculos = new ListarVeiculos();

List<EntradaDeVeiculos> estacionamento = new List<EntradaDeVeiculos>();
int totalVagas = 10;


while (true)
{
    Console.WriteLine("\n1 - Entrada de veículo\n2 - Saida de veículo\n3-Listar veículos\n4 - Mostrar vagas\n0 - Sair");
    int resposta = int.Parse(Console.ReadLine());

    if (resposta == 0) break;
    
    switch (resposta)
    {
        case 1:
            Console.WriteLine("Entre com o modelo do veiculo:");
            string resposta1 = Console.ReadLine();

            Console.WriteLine("Entre com a placa do veiculo:");
            string resposta2 = Console.ReadLine();

            Console.WriteLine("Entre com o horario do veiculo:");
            int resposta3 = int.Parse(Console.ReadLine());

            entradaDeVeiculos.SalvarVeiculo(resposta1, resposta2, resposta3);
            break;
        case 2:

            break;

        case 3:
            listarVeiculos.ExibirVeiculos(resposta);
            break;
    }
}