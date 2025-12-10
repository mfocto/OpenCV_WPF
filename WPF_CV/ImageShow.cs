
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;

namespace WPF_CV;

public class ImageShow : ImageBase
{
    public Mat Main(ImgParam imgParam)
    {
        var src = GetImage(imgParam);
        return src;
    }
}