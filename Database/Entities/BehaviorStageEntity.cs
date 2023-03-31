using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace Database.Entities
{
    [Table("behavior_stages")]
    public class BehaviorStageEntity : BaseModel
    {
        [PrimaryKey("id", false)]
        public int? id { get; set; }
        public int project_id { get; set; }
        public int run_id { get; set; }
        public int behavior_id { get; set; }
        public int stage_index { get; set; }
        public string? request_method { get; set; }
        public string? request_url { get; set; }
        public string? request_headers { get; set; }
        public string? request_body { get; set; }
        public string? response_status_code { get; set; }
        public string? response_headers { get; set; }
        public string? response_body { get; set; }
    }
}
