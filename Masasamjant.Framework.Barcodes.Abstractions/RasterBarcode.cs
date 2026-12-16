namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents information to create raster barcode.
    /// </summary>
    public sealed class RasterBarcode
    {
        private readonly bool[,] pixels;

        public RasterBarcode(int width, int height, bool[,] pixels, string code, string format)
        {
            if (width < 0)
                throw new ArgumentOutOfRangeException(nameof(width), width, "Width must be non-negative.");

            if (height < 0)
                throw new ArgumentOutOfRangeException(nameof(height), height, "Height must be non-negative.");

            Width = width;
            Height = height;
            this.pixels = pixels;
            Code = code;
            Format = format;
        }

        /// <summary>
        /// Gets the width of the barcode.
        /// </summary>
        public int Width { get; }

        /// <summary>
        /// Gets the height of the barcode.
        /// </summary>
        public int Height { get; }

        /// <summary>
        /// Gets two dimensional array of raster bits where <c>true</c> represents black pixel 
        /// and <c>false</c> represents white pixel.
        /// </summary>
        public bool[,] Pixels
        {
            get { return (bool[,])pixels.Clone(); }
        }

        /// <summary>
        /// Gets the code.
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Gets the format of the barcode like EAN-13.
        /// </summary>
        public string Format { get; }
    }
}
