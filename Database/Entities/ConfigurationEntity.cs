using System;
using Postgrest.Attributes;
using Postgrest.Models;
using System.Collections.Generic;

namespace Database.Entities
{

    public static class ConfigIncludeTypes
    {
        public static string TYPE_ALL = "all";
        public static string TYPE_INCLUDE = "include";
        public static string TYPE_EXCLUDE = "exclude";
    }

    // Used to store metadata about a fuzzer generation or run.
    [Table("configurations")]
    public class ConfigurationEntity : BaseModel
    {
        [PrimaryKey("id", false)]
        public int? id { get; set; }
        public int project_id { get; set; }
        public string? name { get; set; }
        public string? description { get; set; }
        public string? config_type { get; set; }
        public List<int>? endpoints { get; set; }
    }
}
