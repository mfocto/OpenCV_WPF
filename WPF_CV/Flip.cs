using OpenCvSharp;
using static OpenCvSharp.Cv2;

namespace WPF_CV;

public class Flip: ImageBase
{
    public Mat Main(string filePath)
    {
        var src = GetImage(filePath);
        Flip(src, src, FlipMode.XY);

        return src;
    }
}