using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace DisplayMatToBitmap
{
    public class Api
    {
        const string dllPath = "OpenCVMatCPlusPlus.dll";

        [DllImport(dllPath,CharSet = CharSet.Ansi,CallingConvention = CallingConvention.Cdecl,EntryPoint = "colorTogray")]
        public static extern void colorTogray([In] ImgType input,out ImgType output);

        // 声明C++释放函数
        [DllImport(dllPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void FreeImgTypeData(IntPtr data);


        public static void colorTogray(ImgType input,out ImageSource output)
        {

            ImgType dst = new ImgType();
            colorTogray(input,out dst);
            Bitmap bitmap = ImgTypeConverter.ImgTypeToBitmap(dst);
            bitmap.Save("bit.png");
            output = ImgTypeConverter.BitmapToImageSource(bitmap);
        }

    }
}
