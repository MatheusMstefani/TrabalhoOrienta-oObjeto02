// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
using ClassesRevenda;

Revenda? revenda = null;

List<Veiculo> veiculos = new List<Veiculo>();

int opcao = -1;

while (opcao != 0)
{
    Console.WriteLine("\n╔══════════════════════════════════════╗");
    Console.WriteLine("║     SISTEMA DE REVENDA AUTOMOTIVA    ║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine("║  1 - Cadastrar Revenda               ║");
    Console.WriteLine("║  2 - Visualizar dados da Revenda     ║");
    Console.WriteLine("║  3 - Adicionar Veículo               ║");
    Console.WriteLine("║  4 - Listar todos os Veículos        ║");
    Console.WriteLine("║  5 - Listar por tipo de Veículo      ║");
    Console.WriteLine("║  0 - Sair                            ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.Write("Escolha uma opção: ");

    if (!int.TryParse(Console.ReadLine(), out opcao)) continue;

    try
    {
        switch (opcao)
        {
            case 1:
                CadastrarRevenda();
                break;
            case 2:
                VisualizarRevenda();
                break;
            case 3:
                AdicionarVeiculo();
                break;
            case 4:
                ListarTodosVeiculos();
                break;
            case 5:
                ListarPorTipo();
                break;
            case 0:
                Console.WriteLine("\nSaindo do sistema...");
                break;
            default:
                Console.WriteLine("\n[AVISO] Opção inválida!");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[ERRO] {ex.Message}");
    }
}


void CadastrarRevenda()
{
    Console.WriteLine("\n--- CADASTRO DA REVENDA ---");
    Console.Write("Nome Fantasia: ");
    string nome = Console.ReadLine() ?? "";

    Console.Write("CNPJ: ");
    string cnpj = Console.ReadLine() ?? "";

    Console.Write("Telefone: ");
    string telefone = Console.ReadLine() ?? "";

    Console.Write("Cidade: ");
    string cidade = Console.ReadLine() ?? "";

    Console.Write("Estado (ex: SC): ");
    string estado = Console.ReadLine() ?? "";

    revenda = new Revenda(nome, cnpj, telefone, cidade, estado);
    Console.WriteLine("\n✓ Revenda cadastrada com sucesso!");
}

void VisualizarRevenda()
{
    if (revenda == null)
    {
        Console.WriteLine("\n[AVISO] Nenhuma revenda cadastrada ainda. Use a opção 1.");
        return;
    }

    Console.WriteLine("\n--- DADOS DA REVENDA ---");
    Console.WriteLine($"Nome Fantasia : {revenda.NomeFantasia}");
    Console.WriteLine($"CNPJ          : {revenda.Cnpj}");
    Console.WriteLine($"Telefone      : {revenda.Telefone}");
    Console.WriteLine($"Cidade/Estado : {revenda.Cidade}/{revenda.Estado}");
    Console.WriteLine($"Veículos no pátio: {veiculos.Count}");
}

void AdicionarVeiculo()
{
    if (revenda == null)
    {
        Console.WriteLine("\n[AVISO] Cadastre a revenda primeiro (opção 1).");
        return;
    }

    Console.WriteLine("\n--- TIPO DE VEÍCULO ---");
    Console.WriteLine("1 - Automóvel");
    Console.WriteLine("2 - Motocicleta");
    Console.WriteLine("3 - Bicicleta");
    Console.WriteLine("4 - Caminhonete");
    Console.WriteLine("5 - Caminhão");
    Console.WriteLine("6 - Utilitário");
    Console.Write("Escolha o tipo: ");

    if (!int.TryParse(Console.ReadLine(), out int tipo)) return;

    Console.WriteLine("\n--- DADOS DO VEÍCULO ---");
    Console.Write("Marca: ");
    string marca = Console.ReadLine() ?? "";

    Console.Write("Modelo: ");
    string modelo = Console.ReadLine() ?? "";

    Console.Write("Ano: ");
    int.TryParse(Console.ReadLine(), out int ano);

    Console.Write("Cor: ");
    string cor = Console.ReadLine() ?? "";

    Console.Write("Preço (R$): ");
    decimal.TryParse(Console.ReadLine(), out decimal preco);

    Console.Write("Placa: ");
    string placa = Console.ReadLine() ?? "";

    Veiculo? veiculo = null;

    switch (tipo)
    {
        case 1:
            Console.Write("Número de Portas: ");
            int.TryParse(Console.ReadLine(), out int portas);

            Console.Write("Número de Passageiros: ");
            int.TryParse(Console.ReadLine(), out int passAuto);

            Console.Write("Combustível (Flex/Gasolina/Diesel/Elétrico): ");
            string combust = Console.ReadLine() ?? "";

            veiculo = new Automovel(marca, modelo, ano, cor, preco, placa, passAuto, portas, combust);
            break;

        case 2: 
            Console.Write("Cilindradas (ex: 150): ");
            int.TryParse(Console.ReadLine(), out int cilind);

            Console.Write("Tipo (Trail/Esportiva/Scooter/Custom): ");
            string tipoMoto = Console.ReadLine() ?? "";

            veiculo = new Motocicleta(marca, modelo, ano, cor, preco, placa, 2, cilind, tipoMoto);
            break;

        case 3: 
            Console.Write("Tipo (Mountain Bike/Speed/Urbana): ");
            string tipoBike = Console.ReadLine() ?? "";

            veiculo = new Bicicleta(marca, modelo, ano, cor, preco, placa, 1, tipoBike);
            break;

        case 4: 
            Console.Write("Capacidade de Carga (kg): ");
            double.TryParse(Console.ReadLine(), out double capCaminhonete);

            Console.Write("Tração (4x2/4x4): ");
            string tracao = Console.ReadLine() ?? "";

            Console.Write("Tipo de Cabine (Simples/Dupla/Estendida): ");
            string cabine = Console.ReadLine() ?? "";

            veiculo = new Caminhonete(marca, modelo, ano, cor, preco, placa, capCaminhonete, tracao, cabine);
            break;

        case 5: 
            Console.Write("Capacidade de Carga (kg): ");
            double.TryParse(Console.ReadLine(), out double capCaminhao);

            Console.Write("Número de Eixos: ");
            int.TryParse(Console.ReadLine(), out int eixos);

            Console.Write("Tipo de Carroceria (Baú/Graneleiro/Tanque/Plataforma): ");
            string carroceria = Console.ReadLine() ?? "";

            veiculo = new Caminhao(marca, modelo, ano, cor, preco, placa, capCaminhao, eixos, carroceria);
            break;

        case 6: 
            Console.Write("Número de Passageiros: ");
            int.TryParse(Console.ReadLine(), out int passUtil);

            Console.Write("Capacidade de Carga (kg): ");
            double.TryParse(Console.ReadLine(), out double capUtil);

            Console.Write("Tipo (SUV/Van/Minivan/Furgão): ");
            string tipoUtil = Console.ReadLine() ?? "";

            Console.Write("Possui Tração 4x4? (S/N): ");
            bool tracao4x4 = Console.ReadLine()?.ToUpper() == "S";

            veiculo = new Utilitario(marca, modelo, ano, cor, preco, placa, passUtil, capUtil, tipoUtil, tracao4x4);
            break;

        default:
            Console.WriteLine("[AVISO] Tipo inválido.");
            return;
    }

    veiculos.Add(veiculo);
    revenda.AdicionarVeiculo(veiculo);
    Console.WriteLine($"\n✓ {veiculo.GetType().Name} adicionado com sucesso!");
}

void ListarTodosVeiculos()
{
    if (revenda == null)
    {
        Console.WriteLine("\n[AVISO] Nenhuma revenda cadastrada.");
        return;
    }

    Console.WriteLine($"\n╔══ REVENDA: {revenda.NomeFantasia} ══╗");
    Console.WriteLine($"   {revenda.Cidade}/{revenda.Estado} | Tel: {revenda.Telefone}");
    Console.WriteLine($"   Total de veículos no pátio: {veiculos.Count}\n");

    if (veiculos.Count == 0)
    {
        Console.WriteLine("Nenhum veículo cadastrado ainda.");
        return;
    }

    foreach (var v in veiculos)
    {
        Console.WriteLine($"Tipo   : {v.GetType().Name}");
        Console.WriteLine($"Resumo : {v}");
        Console.Write("Dados  : ");
        foreach (var (campo, valor) in v.RetornarDados())
            Console.Write($"{campo}: {valor} | ");
        Console.WriteLine("\n" + new string('-', 60));
    }
}

void ListarPorTipo()
{
    if (veiculos.Count == 0)
    {
        Console.WriteLine("\n[AVISO] Nenhum veículo cadastrado ainda.");
        return;
    }

    Console.WriteLine("\n--- FILTRAR POR TIPO ---");
    Console.WriteLine("1 - Automóvel");
    Console.WriteLine("2 - Motocicleta");
    Console.WriteLine("3 - Bicicleta");
    Console.WriteLine("4 - Caminhonete");
    Console.WriteLine("5 - Caminhão");
    Console.WriteLine("6 - Utilitário");
    Console.Write("Escolha o tipo: ");

    if (!int.TryParse(Console.ReadLine(), out int filtro)) return;

    Type? tipoBuscado = filtro switch
    {
        1 => typeof(Automovel),
        2 => typeof(Motocicleta),
        3 => typeof(Bicicleta),
        4 => typeof(Caminhonete),
        5 => typeof(Caminhao),
        6 => typeof(Utilitario),
        _ => null
    };

    if (tipoBuscado == null)
    {
        Console.WriteLine("[AVISO] Tipo inválido.");
        return;
    }

    var filtrados = veiculos.Where(v => v.GetType() == tipoBuscado).ToList();

    if (filtrados.Count == 0)
    {
        Console.WriteLine($"\nNenhum {tipoBuscado.Name} encontrado no pátio.");
        return;
    }

    Console.WriteLine($"\n--- {tipoBuscado.Name.ToUpper()}S NO PÁTIO ({filtrados.Count}) ---");

    foreach (var v in filtrados)
    {
        Console.WriteLine($"Resumo : {v}");
        Console.Write("Dados  : ");
        foreach (var (campo, valor) in v.RetornarDados())
            Console.Write($"{campo}: {valor} | ");
        Console.WriteLine("\n" + new string('-', 60));
    }
}
