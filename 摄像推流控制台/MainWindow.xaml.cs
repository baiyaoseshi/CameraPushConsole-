
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;

namespace 摄像推流控制台
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        CameraStreamer cs;
        public MainWindow()
        {
            InitializeComponent();
            var vm = new VM(cs = new CameraStreamer());
            DataContext = vm;
            cs.LogUpdated += () => Dispatcher.Invoke(() => vm.ChangeLogFromBackground());
            cs.CaptureUpdated += () => Dispatcher.Invoke(() => vm.ChangeCapureFromBackground());
        }
        public class VM : INotifyPropertyChanged
        {
            CameraStreamer cs;
            public VM(CameraStreamer cs)
            {
                this.cs = cs;
            }
            public string log
            {
                get => cs.log;
                set
                {
                    cs.log = value;
                    OnPropertyChanged();
                }
            }
            public string CAMERA_INDEX
            {
                get => cs.CAMERA_ADDRESS;
                set
                {
                    cs.CAMERA_ADDRESS = value;
                    OnPropertyChanged();
                }
            }
            public int CAPTURE_WIDTH
            {
                get => cs.CAPTURE_WIDTH;
                set
                {
                    cs.CAPTURE_WIDTH = value;
                    OnPropertyChanged();
                }
            }
            public int CAPTURE_HEIGHT
            {
                get => cs.CAPTURE_HEIGHT;
                set
                {
                    cs.CAPTURE_HEIGHT = value;
                    OnPropertyChanged();
                }
            }
            public int FPS
            {
                get => cs.FPS;
                set
                {
                    cs.FPS = value;
                    OnPropertyChanged();
                }
            }
            public string RTMP_SERVER
            {
                get => cs.RTMP_SERVER;
                set
                {
                    cs.RTMP_SERVER = value;
                    OnPropertyChanged();
                }
            }
            internal void ChangeLogFromBackground()
            {
                OnPropertyChanged(nameof(log));
            }
            internal void ChangeCapureFromBackground()
            {
                OnPropertyChanged(nameof(CAPTURE_HEIGHT)); 
                OnPropertyChanged(nameof(CAPTURE_WIDTH));
            }
            public event PropertyChangedEventHandler PropertyChanged;
            internal protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(() => {
                try
                {
                    cs.推流();
                    MessageBox.Show("完成推流");
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("推流过程中发生错误：" + ex.Message);
                    MessageBox.Show($"{ex.StackTrace}");
                }            
            });
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Task.Run(() => {
                try
                {
                    Dispatcher.Invoke(() =>
                    {
                        var win = new Window1(cs.RTMP_SERVER, cs.CAPTURE_WIDTH, cs.CAPTURE_HEIGHT, cs.FPS);
                        win.Show();
                    });
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("发生错误：" + ex.Message);
                    MessageBox.Show($"{ex.StackTrace}");
                }
            });
        }
    }
}
