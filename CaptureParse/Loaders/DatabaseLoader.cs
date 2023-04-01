using Database.Entities;
using HttpTokenize;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using SupabaseConnector;

namespace CaptureParse.Loaders
{
    public class DatabaseLoader
    {
        SupabaseClient DbHelper;
        Uri Host;
        public DatabaseLoader(SupabaseClient dbHelper, string host)
        {
            DbHelper = dbHelper;
            Host = new Uri(host);
        }

        public async Task<List<KnownEndpoint>> LoadEndpointsById(List<int> ids)
        {
            List<KnownEndpoint> endpoints = new List<KnownEndpoint>();

            foreach (int i in ids)
            {
                endpoints.Add(await LoadSingleEndpointById(i));
            }

            return endpoints;
        }

        public async Task<KnownEndpoint> LoadSingleEndpointById(int id)
        {
            KnownEndpointEntity endpoint = await DbHelper.GetEndpointById(id);
            return ModelToEndpoint(endpoint);
        }

        private KnownEndpoint ModelToEndpoint(KnownEndpointEntity model)
        {
            HttpMethod method = new HttpMethod(model.method);
            Uri url = new Uri(Host.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
                              + model.url);
            string content = model.content;

            Dictionary<string, List<string>> headers = new Dictionary<string, List<string>>();
            using (StringReader sr = new StringReader(model.headers))
            {
                string line = sr.ReadLine();
                while (line != "" && line != null)
                {
                    string[] header = line.Split(": ", 2);
                    if (!headers.ContainsKey(header[0]))
                    {
                        headers.Add(header[0], new List<string>());
                    }
                    headers[header[0]].Add(header[1]);
                    line = sr.ReadLine();
                }
            }

            Request request = new Request(url, method, content);

            foreach (string key in headers.Keys)
            {
                request.Headers.Add(key, headers[key]);
            }

            return new KnownEndpoint(request, null, model.id);
        }

        public async Task<List<KnownEndpoint>> LoadWithConfiguration(string configName)
        {
            ConfigurationEntity config = await DbHelper.GetConfigurationByName(configName);

            if (config.config_type == ConfigIncludeTypes.TYPE_ALL)
            {
                List<KnownEndpointEntity> endpointEntities = await DbHelper.GetAllEndpoints();
                List<KnownEndpoint> endpoints = new List<KnownEndpoint>();
                foreach (KnownEndpointEntity endpoint in endpointEntities)
                {
                    endpoints.Add(ModelToEndpoint(endpoint));
                }
                return endpoints;
            }
            else if (config.config_type == ConfigIncludeTypes.TYPE_INCLUDE)
            {
                return await LoadEndpointsById(config.endpoints);
            }
            else if (config.config_type == ConfigIncludeTypes.TYPE_EXCLUDE)
            {
                List<KnownEndpointEntity> endpointEntities = await DbHelper.GetAllEndpoints();
                List<KnownEndpoint> endpoints = new List<KnownEndpoint>();
                foreach (KnownEndpointEntity endpoint in endpointEntities)
                {
                    if (!config.endpoints.Contains(endpoint.id ?? -1))
                    {
                        endpoints.Add(ModelToEndpoint(endpoint));
                    }
                }
                return endpoints;
            }
            else
            {
                throw new Exception("Invalid configuration type");
            }
        }
            
    }
}
