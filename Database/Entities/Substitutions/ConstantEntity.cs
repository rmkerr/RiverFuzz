using Postgrest.Attributes;
using Postgrest.Models;

namespace Database.Entities
{
    [Table("output_tokens")]
    public class ConstantEntity : BaseModel
    {
        [PrimaryKey("id", false)]
        public int? id { get; set; }
        public int project_id { get; set; }
        public int stage_id { get; set; }
        public string? name { get; set; }
        public string? value { get; set; }
    }
}