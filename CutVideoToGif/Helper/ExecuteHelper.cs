using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace CutVideoToGif.Helper
{
    public sealed class ProcessResult
    {
        public int ExitCode { get; private set; }
        public string StandardOutput { get; private set; }
        public string StandardError { get; private set; }

        public ProcessResult(int exitCode, string standardOutput, string standardError)
        {
            ExitCode = exitCode;
            StandardOutput = standardOutput;
            StandardError = standardError;
        }
    }

    public static class ExecuteHelper
    {
        public static ProcessResult Execute(string executablePath, string arguments)
        {
            if (string.IsNullOrWhiteSpace(executablePath))
                throw new ArgumentException("可执行文件路径不能为空。", "executablePath");

            if (!File.Exists(executablePath))
                throw new FileNotFoundException("找不到可执行文件。", executablePath);

            using (var process = new Process())
            {
                process.StartInfo = new ProcessStartInfo
                {
                    FileName = executablePath,
                    Arguments = arguments ?? string.Empty,
                    WorkingDirectory = Path.GetDirectoryName(executablePath),
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                if (!process.Start())
                    throw new InvalidOperationException("无法启动进程：" + executablePath);

                Task<string> standardOutput = process.StandardOutput.ReadToEndAsync();
                Task<string> standardError = process.StandardError.ReadToEndAsync();

                process.WaitForExit();
                Task.WaitAll(standardOutput, standardError);

                var result = new ProcessResult(
                    process.ExitCode,
                    standardOutput.Result,
                    standardError.Result);

                if (result.ExitCode != 0)
                {
                    string detail = string.IsNullOrWhiteSpace(result.StandardError)
                        ? result.StandardOutput
                        : result.StandardError;

                    throw new InvalidOperationException(
                        string.Format("进程执行失败，退出代码：{0}。{1}",
                            result.ExitCode,
                            string.IsNullOrWhiteSpace(detail) ? string.Empty : Environment.NewLine + detail.Trim()));
                }

                return result;
            }
        }
    }
}
