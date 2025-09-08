using System;
using System.ComponentModel;
using System.IO;
using System.Security.Cryptography;
using System.Xml.Linq;
using System.Diagnostics;

namespace BMP_example
{
    class BmpImg
    {
        long bytesInRow;
        byte[] pixels;
        byte[] header;
        
        public long xcount { get; private set; }= 0;
        public long MaxDepthReached { get; private set; } = 0;

        public BmpImg(long width, long height)
        {
            byte[] wBytes = BitConverter.GetBytes(width);
            byte[] hBytes = BitConverter.GetBytes(height);

            var header = new byte[]
                {
                    //Antraštė
                    0x42, 0x4d,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0, 
                    //Antraštės informacija
                    0x28, 0x0, 0x0, 0x0,
                    wBytes[0], wBytes[1], wBytes[2], wBytes[3], // width
                    hBytes[0], hBytes[1], hBytes[2], hBytes[3], // height
                    0x1, 0x0,
                    0x4, 0x0, // bits
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    //Spalvų lentelė 
                    0xff, 0xff, 0xff, 0x0,
                    0x0, 0x64, 0x00, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0,
                    0x0, 0x0, 0x0, 0x0
                };
            bytesInRow = (width * 4 + 31) / 32 * 4;
            pixels = new byte[height * bytesInRow];

            this.header = header;
        }
        
        public void SetPixel(long x, long y)
        {
            long pixelIndex = (x / 2) + (y * bytesInRow);
            int byteIndex = x % 2 == 0 ? 4 : 0;
            pixels[pixelIndex] |= (byte)(0b00000001 << byteIndex);
            //xcount += 3; // counter
        }
        
        public long GetPixelColor(long x, long y)
        {
            long pixelIndex = (x / 2) + (y * bytesInRow); 
            byte pixelByte = pixels[pixelIndex];
            byte colorIndex = (x % 2 == 0) ? (byte)(pixelByte >> 4) : (byte)(pixelByte & 0x0F);
            xcount += 3; // counter
            return colorIndex;
        }


        private void DrawLineRecursive(long x0, long y0, long x1, long y1, long dx, long dy, long sx, long sy, long err)
        {
            if (Math.Abs(x1 - x0) <= 1 && Math.Abs(y1 - y0) <= 1)
            {
                SetPixel(x0, y0);
                SetPixel(x1, y1);
                xcount += 3; // counter
                return;
            }

            long midX = (x0 + x1) / 2;
            long midY = (y0 + y1) / 2;

            xcount += 3; // counter

            DrawLineRecursive(x0, y0, midX, midY, dx, dy, sx, sy, err);
            DrawLineRecursive(midX, midY, x1, y1, dx, dy, sx, sy, err);
        }

        public void DrawLine(long x0, long y0, long x1, long y1)
        {
            long dx = Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            long dy = Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            long err = (dx > dy ? dx : -dy) / 2;

            xcount += 3; // counter

            DrawLineRecursive(x0, y0, x1, y1, dx, dy, sx, sy, err);
        }

        public void DrawFilledTriangle(long xl, long yl, long length)
        {
            long h = Convert.ToInt64(Math.Sqrt(Math.Pow(length, 2) - Math.Pow(length / 2, 2)));
            long xt = xl + length / 2;
            long yt = yl - h;

            xcount += 3; // counter

            DrawLine(xl, yl, xl + length, yl); // Base
            DrawLine(xl, yl, xt, yt); // Left side
            DrawLine(xl + length, yl, xt, yt); // Right side

            FloodFill(xl + 1, yl - 1);
            FloodFill(xl + 2, yl - 1);
        }

        public void FloodFill(long x, long y)
        {
            if( GetPixelColor(x,y) != 0)
            {
                xcount += 2; // counter
                return;
            }  
            SetPixel(x, y);
            FloodFill(x+1, y);
            FloodFill(x, y-1);
        }

        public void DrawSierpinskiTriangle(long xl, long yl, long length, long lvl, long maxlvl){
            if (lvl > maxlvl || length <= 6){
                MaxDepthReached = lvl;
                xcount += 3; // counter
                return;
            }
            long h = Convert.ToInt64(Math.Sqrt(Math.Pow(length, 2) - Math.Pow(length / 2, 2)));
            long xlf = xl + length / 4 ;
            long ylf = h/2 + yl;

            xcount += 4; // counter

            DrawFilledTriangle(xlf, ylf, length/2);

            DrawSierpinskiTriangle(xl, yl, length/2, lvl+1, maxlvl);
            DrawSierpinskiTriangle(xl+(length/4)+1, yl+h/2, length/2, lvl+1, maxlvl);
            DrawSierpinskiTriangle(xl+(length/2), yl, length/2, lvl+1, maxlvl);
        }
        
        public void DrawSierpinskiTriangleMax(long xl, long yl, long length, long lvl){
            if (length <= 6){
                MaxDepthReached = lvl;
                xcount += 3; // counter
                return;
            }
            long h = Convert.ToInt64(Math.Sqrt(Math.Pow(length, 2) - Math.Pow(length / 2, 2)));
            long xlf = xl + length / 4 ;
            long ylf = h/2 + yl;

            xcount += 4; // counter

            DrawFilledTriangle(xlf, ylf, length/2);

            DrawSierpinskiTriangleMax(xl, yl, length/2, lvl+1);
            DrawSierpinskiTriangleMax(xl+(length/4)+1, yl+h/2, length/2, lvl+1);
            DrawSierpinskiTriangleMax(xl+(length/2), yl, length/2, lvl+1);
        }
        public void SaveToFile(string filename)
        {
            using (FileStream file = new FileStream(filename, FileMode.Create, FileAccess.Write))
            {
                byte[] fileHeader = new byte[118];
                Array.Copy(header, fileHeader, header.Length);

                long fileSize = fileHeader.Length + pixels.Length;
                fileHeader[2] = (byte)(fileSize & 0xFF);
                fileHeader[3] = (byte)((fileSize >> 8) & 0xFF);
                fileHeader[4] = (byte)((fileSize >> 16) & 0xFF);
                fileHeader[5] = (byte)((fileSize >> 24) & 0xFF);

                file.Write(fileHeader, 0, fileHeader.Length);
                file.Write(pixels, 0, pixels.Length);
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            using (FileStream file = new FileStream("sample.bmp", FileMode.Create, FileAccess.Write))
            {
                var timer = new Stopwatch();

                // // Laikas su rekursijos gyliu
                // for(int i = 0; i < 12; i++){
                //     timer.Reset();
                //     var img = new BmpImg(20000, 20000);
                //     timer.Start();
                //     img.DrawSierpinskiTriangle(0, 1, 20000, 0, i);
                //     timer.Stop();
                //     TimeSpan timeTaken = timer.Elapsed;
                //     Console.WriteLine("Depth: {0}", img.MaxDepthReached);
                //     Console.WriteLine("Time taken: " + timeTaken.ToString(@"ss\.fff"));
                //     //img.SaveToFile("test.bmp");
                // }

                // Laikas su paveiksliuko dydziu
                // var sizes = new List<int>{1000, 2000, 4000, 8000, 16000, 20000};
                // foreach(int size in sizes){
                //     timer.Reset();
                //     var img = new BmpImg(size, size);
                //     timer.Start();
                //     img.DrawSierpinskiTriangle(0, 1, size, 0, 3);
                //     timer.Stop();
                //     TimeSpan timeTaken = timer.Elapsed;
                //     Console.WriteLine("Size: {0} x {0}", size);
                //     Console.WriteLine("Time taken: " + timeTaken.ToString(@"ss\.fff"));
                //     Console.WriteLine();
                //     //img.SaveToFile("test.bmp");
                // }

                // Ivykdytu eil. sk. su rekursijos gyliu
                // for(int i = 0; i < 12; i++){
                //     var img = new BmpImg(20000, 20000);
                //     img.DrawSierpinskiTriangle(0, 1, 20000, 0, i);
                //     Console.WriteLine("Depth: {0}", img.MaxDepthReached);
                //     Console.WriteLine("Executed lines: {0}", img.xcount);
                //     Console.WriteLine();
                // }

                // Ivykdytu eil. sk. su paveiksliuko dydziu
                // var sizes = new List<int>{1000, 2000, 4000, 8000, 16000, 20000};
                // foreach(int size in sizes){
                //     var img = new BmpImg(size, size);
                //     img.DrawSierpinskiTriangle(0, 1, size, 0, 3);
                //     Console.WriteLine("Size: {0} x {0}", size);
                //     Console.WriteLine("Executed lines: {0}", img.xcount);
                //     Console.WriteLine();
                //     //img.SaveToFile("test.bmp");
                // }

                //Max depth
                int size = 20000;
                var img = new BmpImg(size, size);
                //timer.Start();
                img.DrawSierpinskiTriangleMax(0, 1, size, 0);
                Console.WriteLine("Depth: {0}", img.MaxDepthReached);
                //timer.Stop();
                //TimeSpan timeTaken = timer.Elapsed;
                //Console.WriteLine("Time taken: " + timeTaken.ToString(@"m\:ss\.fff"));

                //img.DrawSierpinskiTriangle(0, 1, size, 0, 3);
                img.SaveToFile("test.bmp");
            }
        }
    }
}
