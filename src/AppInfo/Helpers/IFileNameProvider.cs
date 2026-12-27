namespace AppInformation.Helpers;


public interface IFileNameProvider
{
	string GetPathAndFileName(string? extension);
}


public class TempFileNameProvider : IFileNameProvider
{
	private readonly Dictionary<string, int> _counts = new(StringComparer.OrdinalIgnoreCase);
	private string? _stem;

	internal void SetBasePath(string path)
	{
		_stem = path;
		_counts.Clear();
	}

	/// <summary>Return a path with a shared stem and an independent counter for each extension.</summary>
	public string GetPathAndFileName(string? extension)
	{
		var ext = extension?.Trim().TrimStart('.') ?? string.Empty;
		lock (_counts)
		{
			_stem ??= Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
			var count = _counts.GetValueOrDefault(ext);
			string path;
			do
			{
				count++;
				var suffix = count == 1 ? string.Empty : $"-{count}";
				path = _stem + suffix + (ext.Length == 0 ? string.Empty : "." + ext);
			} while (Path.Exists(path));

			_counts[ext] = count;
			return path;
		}
	}
}
