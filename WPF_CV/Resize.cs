using System.Windows;
using OpenCvSharp;
using static OpenCvSharp.Cv2;

namespace WPF_CV;

public class Resize: ImageBase
{
    public Mat Main(ImgParam imgParam)
    {
        using var src = GetImage(imgParam);
        var ret = new Mat();

        var pop = new TwoParamPop("사이즈 팝업", "Width", "Height", true)
        {
            Owner = Application.Current.MainWindow
        };

        bool? result = pop.ShowDialog();
        if (result.HasValue && result.Value)
        {
            PopupValue_two re = pop.ResultValue;
        }
        
        return src;
    }
}