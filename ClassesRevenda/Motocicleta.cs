// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public class Motocicleta : DePassageiros
{
    public int Cilindradas { get; set; }
    public string TipoMoto { get; set; }

    public Motocicleta(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "", int numeroPassageiros = 2, int cilindradas = 0, string tipoMoto = "")
        : base(marca, modelo, ano, cor, preco, placa, numeroPassageiros)
    {
        Cilindradas = cilindradas;
        TipoMoto = tipoMoto;
    }

    public override string ToString()
    {
        return $"Motocicleta {Marca} {Modelo} ({Ano}) {Cilindradas}cc - Placa: {Placa}";
    }

    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string campo, string valor)>
        {
            ("Tipo", "Motocicleta"),
            ("Marca", Marca),
            ("Modelo", Modelo),
            ("Ano", Ano.ToString()),
            ("Cor", Cor),
            ("Preço", Preco.ToString("C")),
            ("Placa", Placa),
            ("Nº Passageiros", NumeroPassageiros.ToString()),
            ("Cilindradas", Cilindradas.ToString()),
            ("Tipo Moto", TipoMoto)
        };
    }
}
