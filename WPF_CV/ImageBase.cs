using System.IO;
using OpenCvSharp;

using static OpenCvSharp.Cv2;

namespace WPF_CV;

public class ImageBase
{
    
    public Mat GetImage(string filePath)
    {
        var mat = new Mat(filePath);
        PyrDown(mat, mat);
        
        return mat;
    }

    public (Mat a, Mat b, Mat c) SplitImage(Mat src)
    {
        Mat[] arr = Split(src);
        return (arr[0], arr[1], arr[2]);
    }
}