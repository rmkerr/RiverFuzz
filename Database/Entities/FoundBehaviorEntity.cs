using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace Database.Entities
{
    [Table("behaviors")]
    public class FoundBehaviorEntity : BaseModel
    {
        [PrimaryKey("id", false)]
        public int? id { get; set; }
        public int project_id { get; set; }
        public int run_id { get; set; }
        public int endpoint_id { get; set; }
        public int stage_count { get; set; }
    }
}
