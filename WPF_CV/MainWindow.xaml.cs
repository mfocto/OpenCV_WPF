using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;
using Path = System.IO.Path;
using Window = System.Windows.Window;

namespace WPF_CV;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private string filePath = "../../../../01_resources/";
    private string[] Images;
    private string fileName;
    private Mat currentImg;
    
    public MainWindow()
    {
        InitializeComponent();
        SetComboBox();
    }

    /// <summary>
    /// 콤보박스 리스트 조회
    /// </summary>
    private void SetComboBox()
    {
        // 이미지 콤보박스 세팅
        try
        {
            Images = Directory.GetFiles(filePath);
            string[] imageNames = new string[Images.Length+1];
            imageNames[0] = "====";
            for (int i = 0; i < Images.Length; i++)
            {
                imageNames[i+1] = Path.GetFileName(Images[i]);
            }
            ImageComboBox.Items.Clear();
            ImageComboBox.SelectedIndex = 0;
            ImageComboBox.ItemsSource = imageNames;
        }
        catch (Exception e)
        {
           MessageBox.Show(e.Message); 
        }
        
        // 클래스 콤보박스 세팅
        try
        {
            Type baseType = typeof(ImageBase);
            
            var classes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => t.IsClass &&
                            t != baseType &&
                            baseType.IsAssignableFrom(t))
                .ToList();
            
            string[] classNames = new string[classes.Count+1]; 
            classNames[0] = "====";

            for (int j = 0; j < classes.Count; j++)
            {
                classNames[j+1] = classes[j].Name;
            }

            ClassComboBox.Items.Clear();
            ClassComboBox.SelectedIndex = 0;
            ClassComboBox.ItemsSource = classNames;
        }
        catch (Exception e)
        { 
            MessageBox.Show(e.Message); 
        }
    }


    // 드래그 기능
    private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }
    
    // 실행버튼 클릭시
    private void RunClassButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            string si = ImageComboBox.Text;   
            string sc = ClassComboBox.Text;
            
            if (string.IsNullOrEmpty(si) || si.Equals("====")) {
                MessageBox.Show("이미지 선택 후 실행해 주십시오");
                return;
            }
            if (string.IsNullOrEmpty(sc) || sc.Equals("====")){ 
                MessageBox.Show("클래스 선택 후 실행해 주십시오");
                return;
            }
            
            
            Type? t = Type.GetType($"WPF_CV.{ClassComboBox.Text}");
            object cl =  Activator.CreateInstance(t);

            Console.WriteLine($"width:{ImgBorder.ActualWidth}");
            Console.WriteLine($"height:{ImgBorder.ActualHeight}");
            ImgParam imgParam = new ImgParam(filePath + si, currentImg, ImgBorder.ActualWidth, ImgBorder.ActualHeight);
            
            var img = t.GetMethod("Main").Invoke(cl, new object?[]{imgParam});

            if (!(img is Mat))
            {
                MessageBox.Show("이미지 형식이 맞지 않습니다.");
                return;
            }
            
           currentImg = (Mat)img; 
            
            ImageView.Source = currentImg.ToBitmapSource();
        }
        catch ( Exception ex )
        {
            Console.WriteLine(ex);
            MessageBox.Show($"클래스 {ClassComboBox.ItemStringFormat} 실행 중 오류 : " + ex.Message);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ReLoading(object sender, RoutedEventArgs e)
    {
        SetComboBox();
    }
}