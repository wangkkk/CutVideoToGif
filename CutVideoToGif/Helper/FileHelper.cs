using System;
using System.Collections.Generic;
using System.IO;

namespace CutVideoToGif.Helper
{
    public static class FileHelper
    {
        public static List<string> GetAllFile(string directoryPath, string extension)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
                throw new ArgumentException("目录路径不能为空。", "directoryPath");

            if (string.IsNullOrWhiteSpace(extension))
                throw new ArgumentException("文件扩展名不能为空。", "extension");

            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException("目录不存在：" + directoryPath);

            string normalizedExtension = extension.Trim();
            if (!normalizedExtension.StartsWith(".", StringComparison.Ordinal))
                normalizedExtension = "." + normalizedExtension;

            var files = new List<string>();

            foreach (string filePath in Directory.GetFiles(directoryPath, "*", SearchOption.TopDirectoryOnly))
            {
                if (string.Equals(Path.GetExtension(filePath), normalizedExtension,
                    StringComparison.OrdinalIgnoreCase))
                {
                    files.Add(filePath);
                }
            }

            files.Sort(StringComparer.OrdinalIgnoreCase);
            return files;
        }
    }
}
