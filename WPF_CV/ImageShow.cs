
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;

namespace WPF_CV;

public class ImageShow : ImageBase
{
    public Mat Main(string filePath)
    {
        var src = GetImage(filePath);
        return src;
    }
}