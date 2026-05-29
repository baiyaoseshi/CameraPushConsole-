
using OpenCvSharp;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;


namespace 摄像推流控制台
{
    public class CameraStreamer
    {
        // 修改以下配置
        public string CAMERA_ADDRESS = "rtsp://admin:SPR2025%3F@192.168.1.65:554";  // 摄像头索引
        public int CAPTURE_WIDTH = 1280;       // 视频宽度
        public int CAPTURE_HEIGHT = 720;      // 视频高度
        public int FPS = 25;                  // 帧率
        public string RTMP_SERVER = "rtmp://192.168.1.111:1935/live/mystream"; // 接收端RTMP地址
        public string log = "";
        public string Log
        {
            get => log;
            set
            {
                log = value;
                LogUpdated?.Invoke();
            }
        }
        public event Action LogUpdated;
        public event Action CaptureUpdated;

        public void 推流()
        {
            // 1. 初始化摄像头捕获
            VideoCapture capture = new VideoCapture(CAMERA_ADDRESS, VideoCaptureAPIs.FFMPEG);

            // 1. 先尝试设置期望的分辨率和帧率
            capture.Set(VideoCaptureProperties.FrameWidth, CAPTURE_WIDTH);
            capture.Set(VideoCaptureProperties.FrameHeight, CAPTURE_HEIGHT);
            capture.Set(VideoCaptureProperties.Fps, FPS);

            if (!capture.IsOpened())
            {
                Log = "摄像头开启失败！";
                return;  // 399, 132
            }
            



            // 2. 配置FFmpeg参数
            var ffmpeg = new Process
            {
                StartInfo = {
                FileName = "ffmpeg",
                Arguments = $"-f rawvideo -pixel_format bgr24 -video_size {CAPTURE_WIDTH = (int)capture.Get(VideoCaptureProperties.FrameWidth)}x{CAPTURE_HEIGHT = (int)capture.Get(VideoCaptureProperties.FrameHeight)} " +
                            $"-framerate {FPS} -i - " +
                            $"-c:v libx264 -preset ultrafast -tune zerolatency -f flv -loglevel quiet {RTMP_SERVER}",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true
            }
            };
            CaptureUpdated?.Invoke();
            // 3. 启动FFmpeg进程
            ffmpeg.Start();
            var inputStream = ffmpeg.StandardInput.BaseStream;
            var frame = new Mat();
            Thread.Sleep(500);

            Log = $"开始推流到 {RTMP_SERVER} (按ESC退出)";

            // 4. 视频捕获和推流循环
            while (true)
            {
                capture.Read(frame);
                if (frame.Empty()) break;
                // 将帧数据写入FFmpeg标准输入
                byte[] frameData = new byte[frame.Total() * frame.ElemSize()];

                Marshal.Copy(frame.Data, frameData, 0, frameData.Length);
                inputStream.Write(frameData, 0, frameData.Length);
                // 显示本地预览
                //Cv2.ImShow("预览", frame);
                if (Cv2.WaitKey(1) == 27) break; // ESC键退出
            }
            // 5. 清理资源
            Cv2.DestroyAllWindows();
            ffmpeg.WaitForExit(500);
            ffmpeg.Close();
        }
    }
}
