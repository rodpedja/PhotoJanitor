using System.Collections.Generic;
using System.IO;

namespace PhotoJanitor
{
    public class DupFile
    {
        public string HashSha1 { get; set; }
        public List<FileInfo> FilesInfos { get; set; }
    }
}