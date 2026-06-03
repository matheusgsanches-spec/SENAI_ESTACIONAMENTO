using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Senai_estacionamento.Models;
using Senai_estacionamento.Services;

namespace Senai_estacionamento.Services
{
 public class EstacionamentoService
    {
        private List<Veiculo> veiculos = new();
        private List<Historico> historico = new();

        private int totalVagas = 10;
        private decimal faturamentoTotal = 0;

        public void EntradaVeiculo()
        {
            if (veiculos.Count >= totalVagas)
            {
                Console.WriteLine("Estacionamento lotado!");
                return;
            }

            Console.Write("Digite a placa: ");
            string placa = Console.ReadLine().ToUpper();

            if (veiculos.Any(v => v.Placa == placa))
            {
                Console.WriteLine("Placa já cadastrada!");
                return;
            }

            Console.Write("Digite o modelo: ");
            string modelo = Console.ReadLine();

            Console.Write("Digite a hora de entrada (HH:mm): ");
            string horaTexto = Console.ReadLine();

            if (!DateTime.TryParse(horaTexto, out DateTime horaEntrada))
            {
                Console.WriteLine("Hora inválida!");
                return;
            }

            veiculos.Add(new Veiculo
            {
                Placa = placa,
                Modelo = modelo,
                HoraEntrada = horaEntrada
            });

            Console.WriteLine("Veículo cadastrado com sucesso!");
        }

        public void SaidaVeiculo()
        {
            Console.Write("Digite a placa: ");
            string placa = Console.ReadLine().ToUpper();

            Veiculo veiculo = veiculos.FirstOrDefault(v => v.Placa == placa);

            if (veiculo == null)
            {
                Console.WriteLine("Veículo não encontrado!");
                return;
            }

            DateTime saida = DateTime.Now;

            TimeSpan tempo = saida - veiculo.HoraEntrada;

            decimal valor = CalcularValor(tempo.TotalHours);

            faturamentoTotal += valor;

            historico.Add(new Historico
            {
                Placa = veiculo.Placa,
                Modelo = veiculo.Modelo,
                Entrada = veiculo.HoraEntrada,
                Saida = saida,
                Horas = tempo.TotalHours,
                Valor = valor
            });

            veiculos.Remove(veiculo);

            Console.WriteLine("\n===== TICKET =====");
            Console.WriteLine($"Placa: {veiculo.Placa}");
            Console.WriteLine($"Modelo: {veiculo.Modelo}");
            Console.WriteLine($"Tempo: {tempo.Hours}h {tempo.Minutes}min");
            Console.WriteLine($"Valor: R$ {valor:F2}");
        }

        public void ListarVeiculos()
        {
            if (veiculos.Count == 0)
            {
                Console.WriteLine("Nenhum veículo estacionado.");
                return;
            }

            foreach (var v in veiculos)
            {
                Console.WriteLine($"Placa: {v.Placa}");
                Console.WriteLine($"Modelo: {v.Modelo}");
                Console.WriteLine($"Entrada: {v.HoraEntrada:HH:mm}");
                Console.WriteLine("------------------");
            }
        }

        public void MostrarVagas()
        {
            Console.WriteLine($"Total: {totalVagas}");
            Console.WriteLine($"Ocupadas: {veiculos.Count}");
            Console.WriteLine($"Livres: {totalVagas - veiculos.Count}");
        }

        public void PesquisarVeiculo()
        {
            Console.Write("Digite a placa: ");
            string placa = Console.ReadLine().ToUpper();

            Veiculo veiculo = veiculos.FirstOrDefault(v => v.Placa == placa);

            if (veiculo == null)
            {
                Console.WriteLine("Não encontrado.");
                return;
            }

            Console.WriteLine($"Placa: {veiculo.Placa}");
            Console.WriteLine($"Modelo: {veiculo.Modelo}");
            Console.WriteLine($"Entrada: {veiculo.HoraEntrada:HH:mm}");
        }

        public void MostrarHistorico()
        {
            foreach (var h in historico)
            {
                Console.WriteLine($"Placa: {h.Placa}");
                Console.WriteLine($"Modelo: {h.Modelo}");
                Console.WriteLine($"Valor Pago: R$ {h.Valor:F2}");
                Console.WriteLine("------------------");
            }
        }

        public void MostrarFaturamento()
        {
            Console.WriteLine($"Faturamento Total: R$ {faturamentoTotal:F2}");
        }

        private decimal CalcularValor(double horas)
        {
            if (horas <= 1)
                return 10;

            if (horas <= 3)
                return 20;

            return 35;
        }
    }
}