namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents properties of generated barcode.
    /// </summary>
    public sealed class BarcodeProperties
    {
        private int moduleWidth = 3;
        private int height = 100;

        /// <summary>
        /// Gets or sets width of the module in pixels.
        /// Default value is 3 pixels.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">If attempt to set value less than 1.</exception>
        public int ModuleWidth
        {
            get { return moduleWidth; }
            set
            {
                if (value != moduleWidth)
                {
                   if (value < 1)
                        throw new ArgumentOutOfRangeException(nameof(ModuleWidth), value, "Module width must be greater than zero.");
                    
                    moduleWidth = value;
                }
            }
        }

        /// <summary>
        /// Gets ot sets height of the barcode in pixels.
        /// Default value is 100 pixels.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">If attempt to set value less than 1.</exception>
        public int Height
        {
            get { return height; }
            set
            {
                if (value != height)
                {
                    if (value < 1)
                        throw new ArgumentOutOfRangeException(nameof(Height), value, "Height must be greater than zero.");

                    height = value;
                }
            }
        }   

        /// <summary>
        /// Gets or sets barcode bar color as named or hexadecimal HTML color.
        /// Default value is "#000000" (black).
        /// </summary>
        public string BarColor { get; set; } = "#000000";

        /// <summary>
        /// Gets or sets background color of the barcode as named or hexadecimal HTML color.
        /// Default value is "#FFFFFF" (white).
        /// </summary>
        public string BackgroundColor { get; set; } = "#FFFFFF";

        /// <summary>
        /// Gets or sets if label is included with barcode or not. 
        /// Default value is <c>true</c>.
        /// </summary>
        public bool IncludeLabel { get; set; } = true;
    }
}
