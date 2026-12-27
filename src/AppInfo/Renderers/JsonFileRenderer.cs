using System.Text.Json;
using System.Text.Json.Serialization;
using AppInformation.Helpers;


namespace AppInformation.Renderers;


public class JsonFileRenderer(IFileNameProvider fileNameProvider, IFileWriter fileWriter)
	: Renderer
{
	internal JsonSerializerOptions? Options { get; init; }

	private static readonly JsonSerializerOptions s_options = new()
		{
			WriteIndented = true,
			Converters =
				{
					new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
				}
		};

	protected override void RenderAppInfo(IAppInfo info)
	{
		var container = BuildContainer(info);

		var path = fileNameProvider.GetPathAndFileName("json");

		using var stream = new MemoryStream();
		JsonSerializer.Serialize(stream, container, Options ?? s_options);

		var file = fileWriter.WriteToFile(path, stream);
		InternalLogger.Log("JSON file written to {0}", file);
	}

//TODO: Replace the object type with a public structured contract type
	private object BuildContainer(IAppInfo info) =>
		info.Fragments.ToArray();
}
