
using LogiSyncLiotierEdi.IServices;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using Newtonsoft.Json;
using LogiSyncLiotierEdi.Models;

namespace LogiSyncLiotierEdi.Watchers
{
    public class EdiCarrefourWatcher : BackgroundService
    {
        private readonly ILogger<EdiCarrefourWatcher> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private FileSystemWatcher _watcher;
        private readonly IConfiguration _configuration;

        public EdiCarrefourWatcher(ILogger<EdiCarrefourWatcher> logger, IServiceScopeFactory serviceScopeFactory, IConfiguration configuration)
        {
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
            _configuration = configuration;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Définissez le chemin du dossier à surveiller
            string folderPath = @_configuration.GetValue<string>("EDI:Carrefour:FolderPath");
            _logger.LogError("Chemin : ", folderPath);
            // Configurez FileSystemWatcher
            _watcher = new FileSystemWatcher(folderPath)
            {
                Filter = "*.*", // Surveille tous les fichiers
            };

            _watcher.Created += OnCreated;
            _watcher.EnableRaisingEvents = true;

            try
            {
                // Continuez à surveiller tant que le service n'est pas arrêté
                while (!stoppingToken.IsCancellationRequested)
                {
                    await Task.Delay(1000, stoppingToken);
                }
            }
            finally
            {
                _watcher.Dispose();
            }
        }

        private void OnCreated(object sender, FileSystemEventArgs e)
        {
            _logger.LogInformation($"JSON file detected: {e.FullPath}");

            Task.Run(async () =>
            {
                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    var ediLprService = scope.ServiceProvider.GetRequiredService<IEdiCarrefourService>();
                    await ediLprService.ProcessCSVFile(e.FullPath);
                }
            });
        }
    }
}
