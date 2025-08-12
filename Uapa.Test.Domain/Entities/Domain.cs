using Uapa.Test.Domain.Common;

namespace Uapa.Test.Domain.Entities
{
    // PFT_TDOMINIO
    public sealed class Domain : BaseEntity
    {
        // Relación al tipo de dominio (FK a TTIPO_DOMINIO)
        public int DomainTypeId { get; set; }          // DOMI_TIPO_DOMINIO
        public DomainType DomainType { get; set; } = null!;

        // Información del dominio
        public int? ListCodeId { get; set; }           // DOMI_CODIGO_LISTA 
        public string? Abbreviation { get; set; }      // DOMI_ABREVIATURA
        public string Description { get; set; } = null!; // DOMI_DESCRIPCION
        public bool IsActive { get; set; } = true;     // DOMI_ESTADO

        
        public ICollection<Place> PlacesByList { get; set; } = new List<Place>(); // LUGA_CODIGO_LISTA
        public ICollection<Place> PlacesByType { get; set; } = new List<Place>(); // LUGA_TIPO_LUGAR
    }

}
