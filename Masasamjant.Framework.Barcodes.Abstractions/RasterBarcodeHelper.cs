using System;
using System.Collections.Generic;
using System.Text;

namespace Masasamjant.Barcodes
{
    public static class RasterBarcodeHelper
    {
        /// <summary>
        /// Generate bitmap (BMP) data from specified <see cref="RasterBarcode"/>.
        /// </summary>
        /// <param name="rasterBarcode">The raster barcode to convert to bitmap data.</param>
        /// <returns>A byte array containing the bitmap (BMP) data.</returns>
        public static byte[] ToBitmapData(this RasterBarcode rasterBarcode)
        {
            int rowSize = (rasterBarcode.Width * 24 + 31) / 32 * 4;
            int dataSize = rowSize * rasterBarcode.Height;
            int fileSize = 54 + dataSize;

            var data = new byte[fileSize];

            WriteBitmapHeader(data, fileSize);
            WriteBitmapInfoHeader(data, rasterBarcode.Width, rasterBarcode.Height);
            WriteBitmapData(data, rasterBarcode, rowSize);

            return data;
        }

        private static void WriteBitmapHeader(byte[] data, int fileSize)
        {
            data[0] = 0x42;
            data[1] = 0x4D;
            BitConverter.GetBytes(fileSize).CopyTo(data, 2);
            BitConverter.GetBytes(54).CopyTo(data, 10);
        }

        private static void WriteBitmapInfoHeader(byte[] data, int width, int height)
        {
            BitConverter.GetBytes(40).CopyTo(data, 14);
            BitConverter.GetBytes(width).CopyTo(data, 18);
            BitConverter.GetBytes(-height).CopyTo(data, 22);
            BitConverter.GetBytes((short)1).CopyTo(data, 26);
            BitConverter.GetBytes((short)24).CopyTo(data, 28);
            // The remaining fields can be zero for uncompressed RGB images (compression, image size, resolution, colors).
        }

        private static void WriteBitmapData(byte[] data, RasterBarcode rasterBarcode, int rowSize)
        {
            int offset = 54;

            for (int y = 0; y < rasterBarcode.Height; y++)
            {
                int rowStart = offset + (y * rowSize);

                for (int x = 0; x < rasterBarcode.Width; x++)
                {
                    byte color = (byte)(rasterBarcode.Pixels[y, x] ? 0 : 255);
                    int pixelOffset = rowStart + (x * 3);
                    data[pixelOffset] = color;
                    data[pixelOffset + 1] = color;
                    data[pixelOffset + 2] = color;
                }
            }
        }
    }
}
