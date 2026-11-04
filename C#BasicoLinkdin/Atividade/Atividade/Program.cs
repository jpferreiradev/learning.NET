using Atividade;
using System.ComponentModel.Design; // Usando o using

Console.WriteLine(" ### Bem- vindo ao banco ### \n ");

List<Cliente> Clientes = new List<Cliente>();  // Criação da lista para armazenar;
ConsultarCliente();
// Estanciando o cliente
//Cliente pessoa1 = new PessoaFisica();
//Cliente pessoa2 = new PessoaJuridica();

 void ConsultarCliente()
{
    Console.WriteLine("Olá,Bem vindo ao banco:");
    Console.WriteLine("Digite o seu código:");
    string codigo = Console.ReadLine();
    Cliente cliente = null;

    // Procurar na lista de clientes que foi criada em cima;
    foreach (Cliente cli in Clientes)
    {
        if (cli.codigo == codigo)
        {
            cliente = cli;
        }
    }

    if (cliente == null)
    {
        Console.WriteLine("Este cliente não existe, para criar um cliente digite S ou N");
        string cadastrarCliente = Console.ReadLine();

        if (cadastrarCliente == "S")
        {
            Console.WriteLine("Digite o código: ");
            string codigoClienteNovo = Console.ReadLine();
            Console.WriteLine("Digite o nome: ");
            string nomeClienteNovo = Console.ReadLine();
            Console.WriteLine("Digite PF ou PJ");
            string tipoPessoa = Console.ReadLine();

            if (tipoPessoa == "PF")

                cliente = new PessoaFisica(codigoClienteNovo, nomeClienteNovo); // falta os construtores

            else

                cliente = new PessoaJuridica(codigoClienteNovo, nomeClienteNovo); // faltas os construtores

            Clientes.Add(cliente);
            ExibirMenu(cliente);
        }


        else
        {
            ConsultarCliente();
        }


    }
}


        void ExibirMenu(Cliente cliente)
        {

            Console.WriteLine($"Olá {cliente.Nome}");
            Console.WriteLine("Digite a opção desejada: ");
            Console.WriteLine($"1 - Extrato: ");
            Console.WriteLine($"2 - Saque: ");
            Console.WriteLine($"3 - Depósito: ");

            string  menu = Console.ReadLine();

            switch (menu) 
            {
                case "1":
                    ExibirExtrato(cliente);
                    break;
                case "2":
                    RealizarSaque(cliente);
                        break;
                case "3":
                    RealizarDeposito(cliente);
                    break;

                default:
                    Console.WriteLine("Digite a opção correta.");
                    ExibirMenu(cliente);
                    break;
            }

        }


        void ExibirExtrato(Cliente cliente)
        {
            Console.WriteLine("----- EXTRATO -----");
            foreach (Movimentacao mov in cliente.Movimentacoes)
            {
                Console.WriteLine($"{mov.Tipo} - {mov.Valor}");
            }

            Console.WriteLine("Deseja exibir o menu novamente? Digite S ou N: ");
            string exibirMenu = Console.ReadLine();
        }


        void RealizarSaque(Cliente cliente)
        {
            Console.WriteLine("Digite o valor que deseja sacar: ");
            string valor = Console.ReadLine();
            cliente.RealizarSaque(Convert.ToDecimal(valor));
            Console.WriteLine("Deseja realizar outra transação? Digite S ou N");
            string realizarTransacao = Console.ReadLine();
            if(realizarTransacao == "S")
            {
                ExibirMenu(cliente);
            }
            else
            {
                Console.WriteLine("Foi um prazer lhe atender, Até mais...");
            }
        
        }
        void RealizarDeposito(Cliente cliente)
        {
            Console.WriteLine("Digite o valor que deseja sacar: ");
            string valor = Console.ReadLine();
            cliente.RealizarDeposito(Convert.ToDecimal(valor));
            Console.WriteLine("Deseja realizar outra transação? Digite S ou N");
            string realizarTransacao = Console.ReadLine();
            if (realizarTransacao == "S")
            {
                ExibirMenu(cliente);
            }
            else
            {
                Console.WriteLine("Foi um prazer lhe atender, Até mais...");
            }
        }







Console.ReadKey();
