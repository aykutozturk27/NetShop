using Microsoft.Extensions.Logging;
using NetShop.Core.Abstractions.Logging;

namespace NetShop.Infrastructure.Logging
{
	public class SerilogAppLogger<T> : IAppLogger<T>
	{
		private readonly ILogger<T> _logger;
		public SerilogAppLogger(ILogger<T> logger) => _logger = logger;

		public void Info(string message, params object[] args) => _logger.LogInformation(message, args);
		public void Warn(string message, params object[] args) => _logger.LogWarning(message, args);
		public void Error(Exception ex, string message, params object[] args) => _logger.LogError(ex, message, args);
	}
}
