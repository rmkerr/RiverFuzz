using HttpTokenize;
using System;
using System.Collections.Generic;
using System.Text;
using Postgrest.Attributes;
using Postgrest.Models;
using Supabase;

namespace Database.Entities
{
    [Table("endpoints")]
    public class KnownEndpointEntity : BaseModel
    {
        [PrimaryKey("id", false)]
        public int? id { get; set; }
        public string? url { get; set; }
        public string? method { get; set; }
        public string? headers { get; set; }
        public string? content { get; set; }
        public string? friendly_name { get; set; }
        // This aims to be a unique identifier for the endpoint, so that we can deduplicate.
        public string? signature { get; set; }

        public int project_id { get; set; }

        public static KnownEndpointEntity FromKnownEndpoint(KnownEndpoint endpoint)
        {
            KnownEndpointEntity model = new KnownEndpointEntity();
            model.url = endpoint.Request.Url.GetComponents(UriComponents.PathAndQuery, UriFormat.UriEscaped);
            model.method = endpoint.Request.Method.ToString();

            StringBuilder sb = new StringBuilder();
            foreach (string key in endpoint.Request.Headers.Keys)
            {
                foreach (string value in endpoint.Request.Headers[key])
                {
                    sb.Append(key);
                    sb.Append(": ");
                    sb.Append(value);
                    sb.Append('\n');
                }
            }
            model.headers = sb.ToString();

            model.content = endpoint.Request.Content;

            model.signature = endpoint.EndpointSignature();

            return model;
        }
    }
}