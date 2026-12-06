using CutVideoToGif.Helper;
using GalaSoft.MvvmLight.Command;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CutVideoToGif.ViewModel
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _filePath;
        private int _videoWidth;
        private string _filter;
        private string _minute;
        private bool _mainEnabled;

        public string FilePath
        {
            get { return _filePath; }
            set { SetProperty(ref _filePath, value); }
        }

        public int VideoWidth
        {
            get { return _videoWidth; }
            set { SetProperty(ref _videoWidth, value); }
        }

        public string Filter
        {
            get { return _filter; }
            set { SetProperty(ref _filter, value); }
        }

        public string Minute
        {
            get { return _minute; }
            set { SetProperty(ref _minute, value); }
        }

        public bool MainEnabled
        {
            get { return _mainEnabled; }
            set { SetProperty(ref _mainEnabled, value); }
        }

        public ICommand StartCutVideoToGifCommand { get; private set; }

        public MainWindowViewModel()
        {
            FilePath = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
            Filter = ".mp4";
            Minute = "2.2";
            VideoWidth = 300;
            MainEnabled = true;

            StartCutVideoToGifCommand = new RelayCommand(StartCutVideoToGifInvoke);
        }

        private async void StartCutVideoToGifInvoke()
        {
            if (!MainEnabled)
                return;

            MainEnabled = false;

            try
            {
                double segmentDuration;
                if (!TryParseNumber(Minute, out segmentDuration) || segmentDuration <= 0 ||
                    double.IsNaN(segmentDuration) || double.IsInfinity(segmentDuration))
                {
                    throw new ArgumentException("分段时长必须是大于零的数字。");
                }

                if (VideoWidth <= 0)
                    throw new ArgumentException("输出宽度必须大于零。");

                GenerationSummary summary = await Task.Run(() =>
                    VideoHelper.GenerateGif(FilePath, Filter, segmentDuration, VideoWidth));

                string message = string.Format(
                    CultureInfo.CurrentCulture,
                    "处理完成：{0} 个视频，生成 {1} 个 GIF。",
                    summary.ProcessedVideoCount,
                    summary.GeneratedGifCount);

                if (summary.Errors.Count > 0)
                {
                    message += Environment.NewLine + Environment.NewLine +
                        "以下文件处理失败：" + Environment.NewLine +
                        string.Join(Environment.NewLine, summary.Errors);
                }

                MessageBox.Show(message, "转换结果", MessageBoxButton.OK,
                    summary.Errors.Count == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "转换失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                MainEnabled = true;
            }
        }

        private static bool TryParseNumber(string value, out double result)
        {
            return double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out result) ||
                double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }

        private void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
                return;

            field = value;
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
