using System.IO;
using System.Windows;
using System.Windows.Controls;
using OpenCvSharp;

using static OpenCvSharp.Cv2;
using Size = OpenCvSharp.Size;
using Window = System.Windows.Window;

namespace WPF_CV;

public class ImageBase
{
    
    public Mat GetImage(ImgParam imgParam)
    {
        var mat = new Mat(imgParam.ImgPath);
        Resize(mat, mat, new Size(imgParam.Width * 0.8, imgParam.Height * 0.8));
        
        return mat;
    }

    public (Mat a, Mat b, Mat c) SplitImage(Mat src)
    {
        Mat[] arr = Split(src);
        return (arr[0], arr[1], arr[2]);
    }
}

public struct ImgParam
{
    public string ImgPath { get; private set; }
    public Mat? currentMat { get; set; }

    public double Width { get; private set; }
    public double Height { get; private set; }
    
    public ImgParam(string imgPath)
    {
        this.ImgPath = imgPath;
    }

    public ImgParam(string imgPath, Mat currentMat)
    {
        this.ImgPath = imgPath;
        this.currentMat = currentMat;
    }
    
    public ImgParam(string imgPath, Mat currentMat, double imgWidth, double imgHeight)
    {
        this.ImgPath = imgPath;
        this.currentMat = currentMat;
        this.Width = imgWidth;
        this.Height = imgHeight;
    }

    public bool IsNullMat()
    {
        return currentMat == null;
    }
}