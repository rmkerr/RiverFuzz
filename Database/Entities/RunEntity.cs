using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace Database.Entities
{

    // Used to store metadata about a fuzzer generation or run.
    [Table("runs")]
    public class RunEntity : BaseModel
    {
        [PrimaryKey("id", false)]
        public int? id { get; set; }
        public int project_id { get; set; }
        public string? name { get; set; }
        public DateTime start_time { get; set; }
        public DateTime end_time { get; set; }
    }
}
