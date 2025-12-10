using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace WPF_CV;

public partial class OneParamPop : Window
{
    public double ResultValue { get; private set; }
    
    public OneParamPop(string title="값 입력창", string description="값을 입력하세요")
    {
        InitializeComponent();
        titleBlock.Text = title;
        MessageText.Text = description;
        
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        
        if (double.TryParse(InputBox.Text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double v))
        {
            ResultValue = v;
            DialogResult = true;
        }
        else
        {
            MessageBox.Show("숫자를 입력해주세요.", "입력 오류",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}