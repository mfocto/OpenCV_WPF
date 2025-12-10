using OpenCvSharp;
using static OpenCvSharp.Cv2;
namespace WPF_CV;

public class Rotation: ImageBase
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
        
        var dst = new Mat();

        using var mat = GetRotationMatrix2D(new Point2f(src.Width/2, src.Height/2), 90, 1);
        
        WarpAffine(src, dst,mat, new Size(src.Width, src.Height));
        return dst;
    }
}