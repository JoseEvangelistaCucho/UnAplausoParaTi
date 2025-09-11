using System.Diagnostics;

namespace UnAplausoParaTi.Logger
{
    public class Log
    {
        private readonly IConfiguration _configuration;

        public Log( IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void LogInformation(string message)
        {
            LogMessage("INFO", message);
        }

        public void LogError(string message, Exception exception = null)
        {
            LogMessage("ERROR", message, exception);
        }

        private void LogMessage(string logLevel, string message, Exception exception = null)
        {
            string rutaLog = _configuration["rutaLog"];

            // Validar y crear la ruta si no existe
            if (!Directory.Exists(rutaLog))
            {
                Directory.CreateDirectory(rutaLog);
            }

            string logFileName = $"Log_{DateTime.Now:ddMMyyyy}.txt";
            string logFilePath = Path.Combine(rutaLog, logFileName);

            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{logLevel}] - {message}";

            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);

            if (exception != null)
            {
                File.AppendAllText(logFilePath, $"Exception Details: {exception}" + Environment.NewLine);
            }
        }


        private static EventLogEntryType GetEventLogEntryType(string logLevel)
        {
            return logLevel.ToUpper() == "ERROR" ? EventLogEntryType.Error : EventLogEntryType.Information;
        }
    }

}