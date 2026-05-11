// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public class Bicicleta : DePassageiros
{
    public string TipoBicicleta { get; set; }

    public Bicicleta(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "", int numeroPassageiros = 1, string tipoBicicleta = "")
        : base(marca, modelo, ano, cor, preco, placa, numeroPassageiros)
    {
        TipoBicicleta = tipoBicicleta;
    }

    public override string ToString()
    {
        return $"Bicicleta {Marca} {Modelo} ({Ano}) - {TipoBicicleta}";
    }
    
    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string campo, string valor)>
        {
            ("Tipo", "Bicicleta"),
            ("Marca", Marca),
            ("Modelo", Modelo),
            ("Ano", Ano.ToString()),
            ("Cor", Cor),
            ("Preço", Preco.ToString("C")),
            ("Placa", Placa),
            ("Nº Passageiros", NumeroPassageiros.ToString()),
            ("Tipo Bicicleta", TipoBicicleta)
        };
    }
}
