using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PhotoJanitor
{
    public class DupFile
    {
        public string HashSha1 { get; set; }
        public List<FileInfo> FilesInfos { get; set; }

        /// <summary>
        /// Size and header of each file, only when the metadata is ignored: the rest is equal in the whole group.
        /// </summary>
        public Dictionary<FileInfo, string> Headers { get; set; }

        public bool DiffersOnlyInMetadata(IEnumerable<FileInfo> files)
        {
            return Headers != null && files.Select(f => Headers[f]).Distinct().Count() > 1;
        }
    }
}
