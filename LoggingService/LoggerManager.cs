using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoggingService
{
    public class LoggerManager : ILoggerManager
    {
        ILogger _logger;
        public LoggerManager(ILogger logger)
        {
            this._logger= logger;
        }
        public void LogDebug(string message) => _logger.Debug(message);        

        public void LogError(string message) => _logger.Error(message);        

        public void LogInformation(string message) => _logger.Information(message);      

        public void LogWarning(string message) => _logger.Warning(message);
        
    }
}
