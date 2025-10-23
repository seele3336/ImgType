using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using LedCalibrationSW.Mvvm;
namespace DisplayMatToBitmap
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window,INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;
        /// <summary>
        /// 触发属性变更通知
        /// </summary>
        /// <param name="propertyName">属性名（不填则自动获取调用者属性名）</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            // 触发事件，通知UI属性已变更
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ImageSource  _myProperty;
        public ImageSource MyProperty
        {
            get => _myProperty;
            set
            {
                _myProperty = value;
                OnPropertyChanged();
            }
        }


        public MainWindow()
        {            
            this.DataContext = this;
            InitializeComponent();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string path = @"C:\WorkProject\Young\LedCal\UledTemplate-question\Uled_B\900.bmp";
            Bitmap bitmap = new Bitmap(path);
            ImageSource myImage;
            Api.colorTogray(ImgTypeConverter.BitmapToImgType(bitmap),out myImage);
            MyProperty = myImage;
            //Disp.Source = MyProperty;
        }
    }
}