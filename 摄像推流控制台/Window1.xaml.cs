using FFmpeg.AutoGen;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace 摄像推流控制台
{
    /// <summary>
    /// Window1.xaml 的交互逻辑
    /// </summary>
    public partial class Window1 : Window
    {
        int width, hight, fps;
        private DispatcherTimer timer;
        private Process ffmpegProcess;
        public Window1(string RTMP_SERVER, int wid, int hig, int fps)
        {
            InitializeComponent();
            ffmpegProcess = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = "-i " + RTMP_SERVER + " -f rawvideo -pix_fmt bgr24 -vcodec rawvideo -",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            width = wid;
            hight = hig;
            this.fps = fps;

            ffmpegProcess.Start();
            ffmpegProcess.ErrorDataReceived += (s, e) => { };
            ffmpegProcess.BeginErrorReadLine();
            // 启动生产者线程来读取帧数据
            Task.Run(() => Producer());

            // 创建一个定时器来定期更新图像
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(1000 / fps);
            timer.Tick += Consumer;
            timer.Start();
        }
        byte[] buffer;
        bool getFrame = true;
        bool playFrame = false;
        bool closeFrame = false;
        private void Producer()
        {
            int frameSize = width * hight * 3;
            byte[] buffer = new byte[frameSize];
            this.buffer = new byte[frameSize];
            while (getFrame)
            {
                int offset = 0;
                while (offset < frameSize)
                {
                    int read = ffmpegProcess.StandardOutput.BaseStream.Read(buffer, offset, frameSize - offset);
                    offset += read;
                }
                // 将读取的帧数据添加到通道中
                if (playFrame)
                {
                    buffer.CopyTo(this.buffer, 0);
                    playFrame = false;
                }
            }
            closeFrame = true;
        }
        private void Consumer(object sender, EventArgs e)
        {
            playFrame = true;
            while (playFrame)
                if (closeFrame) return;
            var bitmap = new WriteableBitmap(width, hight, 96, 96, PixelFormats.Bgr24, null);
            bitmap.WritePixels(new Int32Rect(0, 0, width, hight), buffer, width * 3, 0);
            myImage.Source = bitmap;
        }
        protected override void OnClosed(EventArgs e)
        {
            getFrame = false;
            while (!closeFrame) ;
            try
            {
                ffmpegProcess.Kill();
            }
            catch (Exception ex)
            {

            }
            base.OnClosed(e);
        }
    }
}
