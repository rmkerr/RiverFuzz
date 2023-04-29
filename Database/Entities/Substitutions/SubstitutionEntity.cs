using Postgrest.Attributes;
using Postgrest.Models;

namespace Database.Entities
{
    [Table("substitutions")]
    public class SubstitutionEntity : BaseModel
    {
        public int? id { get; set; }
        public int project_id { get; set; }
        public int target_stage_id { get; set; }
        public int source_stage_id { get; set; }
        public int input_token_id { get; set; }
        public int output_token_id { get; set; }
        public int constant_id { get; set; }
        public string? substitution_type { get; set; }
        public string? debug_metadata { get; set; }

    }
}
