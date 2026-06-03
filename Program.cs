using Senai_estacionamento.Services;

EstacionamentoService estacionamento = new();

int opcao;

do
{
    Console.Clear();

    Console.WriteLine("===== ESTACIONAMENTO =====");
    Console.WriteLine("1 - Entrada de veículo");
    Console.WriteLine("2 - Saída de veículo");
    Console.WriteLine("3 - Listar veículos");
    Console.WriteLine("4 - Mostrar vagas");
    Console.WriteLine("5 - Pesquisar veículo");
    Console.WriteLine("6 - Histórico");
    Console.WriteLine("7 - Faturamento");
    Console.WriteLine("0 - Sair");

    Console.Write("\nEscolha: ");

    int.TryParse(Console.ReadLine(), out opcao);

    Console.Clear();

    switch (opcao)
    {
        case 1:
            estacionamento.EntradaVeiculo();
            break;

        case 2:
            estacionamento.SaidaVeiculo();
            break;

        case 3:
            estacionamento.ListarVeiculos();
            break;

        case 4:
            estacionamento.MostrarVagas();
            break;

        case 5:
            estacionamento.PesquisarVeiculo();
            break;

        case 6:
            estacionamento.MostrarHistorico();
            break;

        case 7:
            estacionamento.MostrarFaturamento();
            break;

        case 0:
            Console.WriteLine("Encerrando...");
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }

    Console.WriteLine("\nPressione ENTER para continuar...");
    Console.ReadLine();

} while (opcao != 0);