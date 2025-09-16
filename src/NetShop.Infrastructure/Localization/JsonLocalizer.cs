using Microsoft.Extensions.Hosting;
using NetShop.Core.Abstractions.Localization;
using System.Text.Json;

namespace NetShop.Infrastructure.Localization
{
	public class JsonLocalizer : ILocalizer
	{
		private readonly Dictionary<string, object> _translations;

		public JsonLocalizer(IHostEnvironment env, string culture = "en")
		{
			var rootPath = env.ContentRootPath;

			var infraPath = Path.Combine(rootPath, "..", "NetShop.Infrastructure", "Localization", "Resources");

			var file = Path.GetFullPath(Path.Combine(infraPath, $"{culture}.json"));

			if (File.Exists(file))
			{
				var json = File.ReadAllText(file);
				_translations = JsonSerializer.Deserialize<Dictionary<string, object>>(json)!;
			}
			else
			{
				_translations = new();
			}
		}

		public string this[string key]
		{
			get
			{
				var value = ResolveKey(key);
				return value ?? key;
			}
		}

		public string this[string key, params object[] args]
		{
			get
			{
				var value = ResolveKey(key);
				return value != null ? string.Format(value, args) : key;
			}
		}

		private string? ResolveKey(string key)
		{
			var parts = key.Split(':');
			object? current = _translations;

			foreach (var part in parts)
			{
				if (current is Dictionary<string, object> dict)
				{
					if (dict.TryGetValue(part, out var next))
					{
						current = next;
					}
					else
					{
						return null;
					}
				}
				else if (current is JsonElement el)
				{
					if (el.ValueKind == JsonValueKind.Object)
					{
						var nested = JsonSerializer.Deserialize<Dictionary<string, object>>(el.GetRawText())!;
						if (nested.TryGetValue(part, out var next))
						{
							current = next;
						}
						else
						{
							return null;
						}
					}
					else if (el.ValueKind == JsonValueKind.String)
					{
						return el.GetString();
					}
				}
			}

			return current switch
			{
				JsonElement el when el.ValueKind == JsonValueKind.String => el.GetString(),
				string str => str,
				_ => null
			};
		}
	}
}
