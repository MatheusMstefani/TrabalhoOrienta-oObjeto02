// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public class Automovel : DePassageiros
{
    public int NumeroPortas { get; set; }
    public string Combustivel { get; set; }

    public Automovel(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "", int numeroPassageiros = 5, int numeroPortas = 4, string combustivel = "")
        : base(marca, modelo, ano, cor, preco, placa, numeroPassageiros)
    {
        NumeroPortas = numeroPortas;
        Combustivel = combustivel;
    }

    public override string ToString()
    {
        return $"Automóvel {Marca} {Modelo} ({Ano}) - {NumeroPortas} portas - Placa: {Placa}";
    }

    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string campo, string valor)>
        {
            ("Tipo", "Automóvel"),
            ("Marca", Marca),
            ("Modelo", Modelo),
            ("Ano", Ano.ToString()),
            ("Cor", Cor),
            ("Preço", Preco.ToString("C")),
            ("Placa", Placa),
            ("Nº Passageiros", NumeroPassageiros.ToString()),
            ("Nº Portas", NumeroPortas.ToString()),
            ("Combustível", Combustivel)
        };
    }
}
