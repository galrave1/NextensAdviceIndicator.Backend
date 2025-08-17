using NextensAdviceIndicator.Core.Models;
using Microsoft.Extensions.Options;
using System.Text.Json;
using Microsoft.Extensions.Hosting;

namespace NextensAdviceIndicator.Infrastructure
{
    public sealed class FileBlobRepository : IBlobRepository
    {
        /// <summary>
        /// for local debuggeng, replace with ILogger
        /// </summary>
        string path = "errors.txt";

        private readonly string _dir;
        private readonly JsonSerializerOptions _jsonOpts = new(JsonSerializerDefaults.Web)
        {
            PropertyNameCaseInsensitive = true
        };

        public FileBlobRepository(IOptions<DataFolderOptions> options, IHostEnvironment env)
        {
            string configured = options.Value.FolderPath ?? "data";
            _dir = Path.IsPathRooted(configured)
                ? configured
                : Path.GetFullPath(Path.Combine(env.ContentRootPath, configured));

            path = Path.Combine(_dir, path);
        }

        public async Task<IReadOnlyList<ClientYear>> GetAllAsync(CancellationToken ct = default)
        {
            if (!Directory.Exists(_dir)) return Array.Empty<ClientYear>();

            List<ClientYear> list = new List<ClientYear>();
            foreach (string file in Directory.EnumerateFiles(_dir, "*.json", SearchOption.TopDirectoryOnly))
            {
                using FileStream fs = File.OpenRead(file);
                try
                {
                    ClientYear? blob = await JsonSerializer.DeserializeAsync<ClientYear>(fs, _jsonOpts, ct);
                    if (blob != null && blob.ClientId != Guid.Empty && blob.Year > 0)
                    {
                        list.Add(blob);
                    }
                    else
                    {
                        // Log invalid blob if needed, e.g. using ILogger
                        File.AppendAllText(path, $"\n{file}, Invalid blob\n");
                    }
                }
                catch (Exception e)
                {
                    // Log the error if needed, e.g. using ILogger
                    File.AppendAllText(path, $"{file}, {e.Message}\n\n");
                }
            }
            return list;
        }
    }
}
