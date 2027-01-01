namespace PhotoJanitor
{
    /// <summary>
    /// A file that could not be processed, and why.
    /// </summary>
    public class FileError
    {
        public FileError(string path, string reason)
        {
            Path = path;
            Reason = reason;
        }

        public string Path { get; }
        public string Reason { get; }
    }
}
