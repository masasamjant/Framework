namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents barcode image.
    /// </summary>
    public interface IBarcodeImage
    {
        /// <summary>
        /// Gets the native image object.
        /// </summary>
        /// <returns>A native image.</returns>
        object GetNativeImage();
    }
}
