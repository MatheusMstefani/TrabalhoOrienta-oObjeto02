// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public class Caminhonete : DeCarga
{
    public string TipoTracao { get; set; } 
    public string TipoCabine { get; set; }

    public Caminhonete(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "", double capacidadeCargaKg = 0, string tipoTracao = "", string tipoCabine = "")
        : base(marca, modelo, ano, cor, preco, placa, capacidadeCargaKg)
    {
        TipoTracao = tipoTracao;
        TipoCabine = tipoCabine;
    }

    public override string ToString()
    {
        return $"Caminhonete {Marca} {Modelo} ({Ano}) {TipoTracao} - Placa: {Placa}";
    }

    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string campo, string valor)>
        {
            ("Tipo", "Caminhonete"),
            ("Marca", Marca),
            ("Modelo", Modelo),
            ("Ano", Ano.ToString()),
            ("Cor", Cor),
            ("Preço", Preco.ToString("C")),
            ("Placa", Placa),
            ("Cap. Carga (kg)", CapacidadeCargaKg.ToString()),
            ("Tração", TipoTracao),
            ("Cabine", TipoCabine)
        };
    }
}
