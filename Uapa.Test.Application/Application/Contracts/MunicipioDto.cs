namespace Uapa.Test.Application.Application.Contracts
{
    public class MunicipioDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = default!;
        public string Nombre { get; set; } = default!;
        public int DepartamentoId { get; set; }
    }
}
