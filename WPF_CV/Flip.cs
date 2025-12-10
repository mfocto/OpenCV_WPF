using System.Windows;
using OpenCvSharp;
using static OpenCvSharp.Cv2;

namespace WPF_CV;

public class Flip: ImageBase
{
    public Mat Main(ImgParam imgParam)
    {
        var src = new Mat();
        if (imgParam.IsNullMat())
        {
            src = GetImage(imgParam);
        }
        else
        {
            src = imgParam.currentMat;
        }

        Flip(src, src, FlipMode.XY);

        return src;
    }
}