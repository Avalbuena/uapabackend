using Uapa.Test.Domain.Common;

namespace Uapa.Test.Domain.Entities
{
    // PFT_TTIPO_DOMINIO
    public sealed class DomainType : BaseEntity
    {
        public string Name { get; set; } = null!;      // TIDO_NOMBRE
        public string? Description { get; set; }       // TIDO_DESCRIPCION
        public bool IsActive { get; set; } = true;     // TIDO_ESTADO

        // Navegación
        public ICollection<Domain> Domains { get; set; } = new List<Domain>();
    }

}
