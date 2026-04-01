using Emgu;
using Emgu.CV;
using Emgu.CV.Cuda;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Intelligence_WindowsForm.Image
{
    class ImageProcessing
    {
        public Image<Bgr, byte> _ImgInput { get; set; }

        public ImageProcessing()
        {
            _ImgInput = null;
        }
        public ImageProcessing(string path)
        {
            _ImgInput = new Image<Bgr, byte>(path);
        }

        public Bitmap ApplyCanny(double tresh = 50.0, double treshLink = 20.0)
        {
            Image<Gray, byte> _imgCanny = new Image<Gray, byte>(_ImgInput.Width, _ImgInput.Height, new Gray(0));
            _imgCanny = _ImgInput.Canny(tresh, treshLink);
            return _imgCanny.Bitmap;
        }
        public Bitmap Sobel()
        {
            Image<Gray, byte> _imgGray = _ImgInput.Convert<Gray, byte>();
            Image<Gray, float> _imgSobel = new Image<Gray, float>(_ImgInput.Width, _ImgInput.Height, new Gray(0));
            _imgSobel = _imgGray.Sobel(1, 1, 3);
            return _imgSobel.Bitmap;
        }
        public Bitmap Laplacian()
        {
            Image<Gray, byte> _imgGray = _ImgInput.Convert<Gray, byte>();
            Image<Gray, float> _imgLaplacian = new Image<Gray, float>(_ImgInput.Width, _ImgInput.Height, new Gray(0));
            _imgLaplacian = _imgGray.Laplace(3);
            return _imgLaplacian.Bitmap;
        }
        public Bitmap Binarize()
        {
            Image<Gray, byte> _imgGray = _ImgInput.Convert<Gray, byte>();
            //pictureBox1.Image = _imgGray.Bitmap;
            //Binaziation threshloding
            Image<Gray, byte> _imgBinarize = new Image<Gray, byte>(_imgGray.Width, _imgGray.Height, new Gray(0));

            //CvInvoke.AdaptiveThreshold(_imgGray, _imgBinarize, 255, Emgu.CV.CvEnum.AdaptiveThresholdType.GaussianC, Emgu.CV.CvEnum.ThresholdType.Binary, 5, 0.0);
            CvInvoke.AdaptiveThreshold(_imgGray, _imgBinarize, 255, Emgu.CV.CvEnum.AdaptiveThresholdType.MeanC, Emgu.CV.CvEnum.ThresholdType.Binary, 5, 0.0);
            double threshold = CvInvoke.Threshold(_imgGray, _imgBinarize, 120, 255, Emgu.CV.CvEnum.ThresholdType.Trunc);

            //CvInvoke.Threshold(_imgGray,_imgBinarize, 50, 255, Emgu.CV.CvEnum.ThresholdType.Binary);
            //CvInvoke.Threshold(_imgGray,_imgBinarize, 50, 255, Emgu.CV.CvEnum.ThresholdType.BinaryInv);
            return _imgBinarize.Bitmap;
        }
        public Bitmap MeanShiftSegmentation()
        {
            Image<Bgra, byte> _imgOutput = new Image<Bgra, byte>(_ImgInput.Size);

            CudaImage<Bgra, byte> cudaImage = new CudaImage<Bgra, byte>(_ImgInput);
            //CudaInvoke.MeanShiftSegmentation(cudaImage, _imgOutput, 15, 30, 50, new MCvTermCriteria(10), null);
            CudaInvoke.MeanShiftSegmentation(cudaImage, _imgOutput, 15, 30, 50, new MCvTermCriteria(10));

            return _imgOutput.Bitmap;
        }
        public Bitmap bGR()
        {
            Image<Gray, byte> _imgOutput = new Image<Gray, byte>(_ImgInput.Width, _ImgInput.Height, new Gray(0));
            //_imgOutput = _ImgInput.Convert<Gray, byte>();

            CvInvoke.CvtColor(_ImgInput, _imgOutput, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);
           

            CvInvoke.Imshow("MSS", _imgOutput);
            return _imgOutput.Bitmap;
        }
        public Bitmap bCr()
        {
            Image<Ycc, byte> _imgOutput = new Image<Ycc, byte>(_ImgInput.Width, _ImgInput.Height);
            Image<Bgr, byte> _imgFinalOutput = new Image<Bgr, byte>(_ImgInput.Width, _ImgInput.Height);
            //_imgOutput = _ImgInput.Convert<Gray, byte>();

            //CvInvoke.CvtColor(_ImgInput, _imgOutput, Emgu.CV.CvEnum.ColorConversion.Bgr2YCrCb);
            //_imgFinalOutput = _imgOutput.Data;
            CvInvoke.Imshow("YCC", _imgOutput);
            return _imgOutput.Bitmap;
        }
        public Bitmap bGRHSV()
        {
            return null;
        }
        public Bitmap bGRIUV()
        {
            return null;
        }
        public Bitmap bGRLab()
        {
            return null;
        }
        public Bitmap bGRHSL()
        {
            return null;
        }
    }
}
