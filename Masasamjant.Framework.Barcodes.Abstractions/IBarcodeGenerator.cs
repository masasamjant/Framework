namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents barcode generator.
    /// </summary>
    public interface IBarcodeGenerator
    {
        /// <summary>
        /// Gets the type of the generated barcode.
        /// </summary>
        string BarcodeType { get; }
    }
}
