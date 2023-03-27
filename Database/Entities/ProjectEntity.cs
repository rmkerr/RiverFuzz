using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace Database.Entities
{

    [Table("projects")]
    public class ProjectEntity : BaseModel
    {
        [PrimaryKey("id", false)]
        public int? id { get; set; }
        public string? project_name { get; set; }
        DateTime? created_at { get; set; }
    }

}