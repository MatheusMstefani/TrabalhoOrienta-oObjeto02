// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public class Utilitario : DeMisto
{
    public string TipoUtilitario { get; set; }
    public bool PossuiTracao4x4 { get; set; }

    public Utilitario(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "", int numeroPassageiros = 0, double capacidadeCargaKg = 0, string tipoUtilitario = "", bool possuiTracao4x4 = false)
        : base(marca, modelo, ano, cor, preco, placa, numeroPassageiros, capacidadeCargaKg)
    {
        TipoUtilitario = tipoUtilitario;
        PossuiTracao4x4 = possuiTracao4x4;
    }

    public override string ToString()
    {
        return $"Utilitário {Marca} {Modelo} ({Ano}) {TipoUtilitario} - Placa: {Placa}";
    }

    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string campo, string valor)>
        {
            ("Tipo", "Utilitário"),
            ("Marca", Marca),
            ("Modelo", Modelo),
            ("Ano", Ano.ToString()),
            ("Cor", Cor),
            ("Preço", Preco.ToString("C")),
            ("Placa", Placa),
            ("Nº Passageiros", NumeroPassageiros.ToString()),
            ("Cap. Carga (kg)", CapacidadeCargaKg.ToString()),
            ("Tipo Utilitário", TipoUtilitario),
            ("Tração 4x4", PossuiTracao4x4 ? "Sim" : "Não")
        };
    }
}
