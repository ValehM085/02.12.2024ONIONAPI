using Domain.Common;

namespace Domain.Entities
{
    public class Country : BaseEntity
    {
        public string Name { get; set; }
        public string Population { get; set; }
        public int RegionId { get; set; }
        public Region Region { get; set; }
    }
}
