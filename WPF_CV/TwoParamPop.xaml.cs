using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace WPF_CV;

public partial class TwoParamPop : Window
{
    private bool isSize = false;
    public PopupValue_two ResultValue { get; private set; }
    private double imgMaxWidth;
    private double imgMaxHeight;

    public TwoParamPop(string title, string t1, string t2, bool isSize)
    {
        //메인 이미지창의 크기
        var main = this.Owner as MainWindow;

        imgMaxWidth = main.ImageView.Width;
        imgMaxHeight = main.ImageView.Height;
        
        InitializeComponent();
        titleBlock.Text = title;
        MessageText1.Text = t1 + $" max: {imgMaxWidth}";
        MessageText2.Text = t2 + $" max: {imgMaxHeight}";
        this.isSize = isSize;
    }
    
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (isSize)
        {
            

            if (double.Parse(InputBox1.Text) > imgMaxWidth || double.Parse(InputBox2.Text) > imgMaxHeight)
            {
                MessageBox.Show($"최대 크기를 넘겼습니다. \nWidth: (0 - {imgMaxWidth})\nHeight: (0-{imgMaxHeight})\n이내로 입력하십시오");
                return;
            }
        }
        
        if (double.TryParse(InputBox1.Text, NumberStyles.Float,
            CultureInfo.InvariantCulture, out double v1) && double.TryParse(InputBox2.Text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double v2)
            )
        {
            ResultValue = new PopupValue_two(v1, v2);
            DialogResult = true;
        }
        else
        {
            MessageBox.Show("숫자를 입력해주세요.", "입력 오류",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }
}