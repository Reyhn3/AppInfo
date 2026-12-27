using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using AppInformation.Helpers;
using AppInformation.Renderers;


namespace AppInformation;


public static class OutputExtensions
{
	// Keep naming state scoped to the builder without changing IOutputBuilder.
	private static readonly ConditionalWeakTable<IOutputBuilder, TempFileNameProvider> s_names = new();

	extension(IAppInfo appInfo)
	{
		public IOutputBuilder WithDefaultOutput() =>
			AppInfo.CreateDefaultOutputBuilder(appInfo);

		public IOutputBuilder WithOutput(
			Action<IOutputBuilder> configure)
		{
			var builder = AppInfo.CreateEmptyOutputBuilder(appInfo);
			configure(builder);
			return builder;
		}
	}


	extension(IOutputBuilder builder)
	{
		public IOutputBuilder ToConsole() =>
			builder.AddRenderer(new ConsoleRenderer());

		public IOutputBuilder ToTrace() =>
			builder.AddRenderer(new TraceRenderer());

		public IOutputBuilder ToLog(Action<string, object?[]> logger) =>
			builder.AddRenderer(new LogRenderer(logger));

		/// <summary>Set the output path without the extension. The parent directory must exist.</summary>
		public IOutputBuilder WithFileName(string basePath)
		{
			s_names.GetOrCreateValue(builder).SetBasePath(basePath);
			return builder;
		}

		/// <summary>Write the report as UTF-8 text.</summary>
		public IOutputBuilder ToTextFile() =>
			builder.ToTextFile(Encoding.UTF8);

		/// <summary>Write the report using the supplied text encoding.</summary>
		public IOutputBuilder ToTextFile(Encoding encoding) =>
			builder.AddRenderer(
				new TextFileRenderer(
					s_names.GetOrCreateValue(builder),
					new FileWriter(encoding, FileMode.CreateNew)));

		/// <summary>Write indented UTF-8 JSON with camel-case enum names.</summary>
		public IOutputBuilder ToJsonFile() =>
			builder.ToJsonFile(null);

		/// <summary>Write UTF-8 JSON with custom serialization options or the defaults when null.</summary>
		public IOutputBuilder ToJsonFile(JsonSerializerOptions? options) =>
			builder.AddRenderer(
				new JsonFileRenderer(
					s_names.GetOrCreateValue(builder),
					new FileWriter(Encoding.UTF8, FileMode.CreateNew)) { Options = options });
	}
}
