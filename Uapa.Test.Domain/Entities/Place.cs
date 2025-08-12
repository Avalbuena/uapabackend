using Uapa.Test.Domain.Common;

namespace Uapa.Test.Domain.Entities
{
    // PFT_TLUGAR
    public sealed class Place : BaseEntity
    {
        //  (FK a TDOMINIO)
        public int ListDomainId { get; set; }          // LUGA_CODIGO_LISTA
        public Domain ListDomain { get; set; } = null!;

        // Tipo de lugar (FK a TDOMINIO: DEPARTAMENTO o MUNICIPIO)
        public int PlaceTypeDomainId { get; set; }     // LUGA_TIPO_LUGAR
        public Domain PlaceTypeDomain { get; set; } = null!;

        // Identificadores y datos del lugar
        public string Code { get; set; } = null!;      // LUGA_CODIGO_LUGAR (DANE: 2 o 5 dígitos)
        public string Description { get; set; } = null!; // LUGA_DESCRIPCION
        public bool IsActive { get; set; } = true;     // LUGA_ESTADO

        // Jerarquía (self-FK: municipio -> departamento)
        public int? ParentPlaceId { get; set; }        // LUGA_DEPENDE (NULL para depto)
        public Place? ParentPlace { get; set; }
        public ICollection<Place> Children { get; set; } = new List<Place>();
    }

}
