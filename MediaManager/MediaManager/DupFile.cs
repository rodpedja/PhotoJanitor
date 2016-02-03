using System.Collections.Generic;
using System.IO;

namespace MediaManager
{
    public class DupFile
    {
        public string HashSha1 { get; set; }
        public List<FileInfo> FilesInfos { get; set; }
    }
}