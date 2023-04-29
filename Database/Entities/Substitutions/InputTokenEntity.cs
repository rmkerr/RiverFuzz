using Postgrest.Attributes;
using Postgrest.Models;

namespace Database.Entities
{
    [Table("input_tokens")]
    public class InputTokenEntity : BaseModel
    {
        [PrimaryKey("id", false)]
        public int? id { get; set; }
        public int project_id { get; set; }
        public int stage_id { get; set; }
        public string? name { get; set; }
        public string? description { get; set; }
        public string? location { get; set; }
        public string? example_value { get; set; }
    }
}