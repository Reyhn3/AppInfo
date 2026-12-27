using System.Text;


namespace AppInformation.Helpers;


public interface IFileWriter
{
	FileInfo? WriteToFile(string pathAndFileName, string? contents);
	FileInfo? WriteToFile(string pathAndFileName, Stream contents);
}


public class FileWriter : IFileWriter
{
	private readonly Encoding _encoding = Encoding.UTF8;
	private readonly FileMode _mode = FileMode.Create;

	/// <summary>Write UTF-8 text or binary data to the specified file.</summary>
	public FileWriter() {}

	internal FileWriter(Encoding encoding, FileMode mode)
	{
		_encoding = encoding;
		_mode = mode;
	}

	public FileInfo? WriteToFile(string pathAndFileName, string? contents)
	{
		try
		{
			InternalLogger.Log("Writing string to file '{0}'", pathAndFileName);
			using var stream = new FileStream(pathAndFileName, _mode, FileAccess.Write);
			using var writer = new StreamWriter(stream, _encoding);
			writer.Write(contents);
			return new FileInfo(pathAndFileName);
		}
		catch (Exception ex)
		{
			InternalLogger.Log("Exception caught when writing string to file '{0}': {1}", pathAndFileName, ex);
			return null;
		}
	}

	public FileInfo? WriteToFile(string pathAndFileName, Stream contents)
	{
		try
		{
			InternalLogger.Log("Writing stream to file '{0}'", pathAndFileName);
			using var fileStream = new FileStream(pathAndFileName, _mode, FileAccess.Write);
			contents.Seek(0, SeekOrigin.Begin);
			contents.CopyTo(fileStream);
			return new FileInfo(pathAndFileName);
		}
		catch (Exception ex)
		{
			InternalLogger.Log("Exception caught when writing stream to file '{0}': {1}", pathAndFileName, ex);
			return null;
		}
	}
}
