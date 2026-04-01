using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tesseract;

namespace Intelligence_WindowsForm.Image
{
    public class ImageProcessingText
    {
        public static string ConvertImageToString(string path)
        {
            var img = new Bitmap(path);
            var ocr = new TesseractEngine("./tessdata", "eng", EngineMode.TesseractAndLstm);//.TesseractAndCube);
            var page = ocr.Process(img);
            return page.GetText();
        }
    }
}
