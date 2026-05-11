// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public class Caminhao : DeCarga
{
    public int NumeroEixos { get; set; }
    public string TipoCarroceria { get; set; }

    public Caminhao(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "", double capacidadeCargaKg = 0, int numeroEixos = 0, string tipoCarroceria = "")
        : base(marca, modelo, ano, cor, preco, placa, capacidadeCargaKg)
    {
        NumeroEixos = numeroEixos;
        TipoCarroceria = tipoCarroceria;
    }

    public override string ToString()
    {
        return $"Caminhão {Marca} {Modelo} ({Ano}) {NumeroEixos} eixos - Placa: {Placa}";
    }

    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string campo, string valor)>
        {
            ("Tipo", "Caminhão"),
            ("Marca", Marca),
            ("Modelo", Modelo),
            ("Ano", Ano.ToString()),
            ("Cor", Cor),
            ("Preço", Preco.ToString("C")),
            ("Placa", Placa),
            ("Cap. Carga (kg)", CapacidadeCargaKg.ToString()),
            ("Nº Eixos", NumeroEixos.ToString()),
            ("Tipo Carroceria", TipoCarroceria)
        };
    }
}
