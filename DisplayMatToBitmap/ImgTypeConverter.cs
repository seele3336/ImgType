using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Color = System.Drawing.Color;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace DisplayMatToBitmap
{
    public static class ImgTypeConverter
    {
        public static ImgType BitmapToImgType(Bitmap bmp)
        {
            PixelFormat format = bmp.PixelFormat;

            if (format == PixelFormat.Format8bppIndexed)
            {
                // Grayscale image
                BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, bmp.PixelFormat);
                int bytes = bmpData.Stride * bmp.Height;
                IntPtr ptr = bmpData.Scan0;
                byte[] buffer = new byte[bytes];
                Marshal.Copy(ptr, buffer, 0, bytes);
                bmp.UnlockBits(bmpData);

                return new ImgType(buffer, bmp.Width, bmp.Height, 1);
            }
            else if (format == PixelFormat.Format24bppRgb)
            {
                // RGB image
                BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, bmp.PixelFormat);
                int bytes = bmpData.Stride * bmp.Height;
                IntPtr ptr = bmpData.Scan0;
                byte[] buffer = new byte[bytes];
                Marshal.Copy(ptr, buffer, 0, bytes);
                bmp.UnlockBits(bmpData);

                return new ImgType(buffer, bmp.Width, bmp.Height, 3);
            }
            else
            {
                throw new NotSupportedException("Unsupported bitmap format.");
            }
        }

        public static Bitmap ImgTypeToBitmap(ImgType img)
        {
            if (img.width <= 0 || img.height <= 0 || (img.channels != 1 && img.channels != 3) || img.data == IntPtr.Zero)
            {
                throw new ArgumentException("无效的ImgType数据");
            }

            // 根据通道数选择像素格式
            PixelFormat format = img.channels == 3 ? PixelFormat.Format24bppRgb : PixelFormat.Format8bppIndexed;
            Bitmap bmp = new Bitmap(img.width, img.height, format);

            // 若为单通道（灰度图），需设置调色板
            if (img.channels == 1)
            {
                var palette = bmp.Palette;
                for (int i = 0; i < 256; i++)
                {
                    palette.Entries[i] = Color.FromArgb(i, i, i);
                }
                bmp.Palette = palette;
            }

            // 锁定Bitmap并拷贝数据
            Rectangle rect = new Rectangle(0, 0, img.width, img.height);
            System.Drawing.Imaging.BitmapData bmpData = bmp.LockBits(rect, System.Drawing.Imaging.ImageLockMode.WriteOnly, format);
            int dataSize = img.width * img.height * img.channels;
            int imgRowBytes = img.width * img.channels; // ImgType每行有效数据（无对齐）
            int bmpStride = bmpData.Stride;             // Bitmap每行实际字节（含对齐填充）

            // 逐行拷贝：关键是跳过Bitmap的对齐填充
            for (int y = 0; y < img.height; y++)
            {
                // ImgType第y行的起始地址
                IntPtr imgRowPtr = new IntPtr(img.data.ToInt64() + y * imgRowBytes);
                // Bitmap第y行的起始地址
                IntPtr bmpRowPtr = new IntPtr(bmpData.Scan0.ToInt64() + y * bmpStride);

                // 只拷贝当前行的有效数据（避免填充字节干扰）
                byte[] rowData = new byte[imgRowBytes];
                Marshal.Copy(imgRowPtr, rowData, 0, imgRowBytes); // 从C++内存读当前行
                Marshal.Copy(rowData, 0, bmpRowPtr, imgRowBytes); // 写入Bitmap当前行
            }
            bmp.UnlockBits(bmpData);

            // 释放C++分配的非托管内存（关键！避免内存泄漏）
            Api.FreeImgTypeData(img.data);
            img.data = IntPtr.Zero;

            return bmp;
        }

        public static ImageSource BitmapToImageSource(Bitmap bmp)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                ms.Position = 0;
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.StreamSource = ms;
                bi.CacheOption = BitmapCacheOption.OnLoad;
                bi.EndInit();
                return bi;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential,Pack =1)]
    public struct ImgType
    {
        public int height;      // 图像高度
        public int width;      // 图像宽度
        public int channels;      // 通道数
        public IntPtr data; // 图像数据（非托管内存）

        public ImgType() 
        {
            height = width = channels = 0;
            data = IntPtr.Zero;          
        }

        public ImgType(byte[] buffer, int w, int h, int c = 1)
        {
            if (buffer == null)
                throw new ArgumentNullException(nameof(buffer));
            if (w <= 0 || h <= 0)
                throw new ArgumentOutOfRangeException("图像宽度和高度必须为正数");
            if (c != 1 && c != 3)
                throw new ArgumentOutOfRangeException("只支持1或3个通道");

            this.width = w;
            this.height = h;
            this.channels = c;

            // 分配非托管内存并复制数据
            data = Marshal.AllocHGlobal(buffer.Length);
            Marshal.Copy(buffer, 0, data, buffer.Length);
        }
    }

}
