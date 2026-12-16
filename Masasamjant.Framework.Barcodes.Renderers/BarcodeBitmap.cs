using System.Drawing;

namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents barcode bitmap image.
    /// </summary>
    public sealed class BarcodeBitmap : IBarcodeImage, IDisposable, ISupportIsDisposed
    {
        private readonly Bitmap bitmap;
        private long disposed = 0L;

        /// <summary>
        /// Initializes new instance of the <see cref="BarcodeBitmap"/> class.
        /// </summary>
        /// <param name="bitmap">The bitmap image of the barcode.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="bitmap"/> is <c>null</c>.</exception>
        public BarcodeBitmap(Bitmap bitmap)
        {
            this.bitmap = bitmap ?? throw new ArgumentNullException(nameof(bitmap));
        }

        /// <summary>
        /// Finalizes current instance.
        /// </summary>
        ~BarcodeBitmap()
        {
            Dispose(false);
        }

        /// <summary>
        /// Gets whether or not instance is disposed.
        /// </summary>
        public bool IsDisposed
        {
            get { return Interlocked.Read(ref disposed) != 0L; }
        }

        /// <summary>
        /// Gets the bitmap.
        /// </summary>
        /// <returns>A bitmap image of the barcode.</returns>
        /// <exception cref="ObjectDisposedException">If instance is disposed.</exception>
        public Bitmap GetBitmap()
        {
            ObjectDisposedException.ThrowIf(IsDisposed, this);
            return bitmap;
        }

        /// <summary>
        /// Disposes current instance.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (Interlocked.CompareExchange(ref disposed, 1L, 0L) == 0L)
            {
                if (disposing)
                {
                    if (OperatingSystem.IsWindows() && OperatingSystem.IsWindowsVersionAtLeast(6, 1))
                    {
                        bitmap.Dispose();
                    }
                }
            }
        }

        object IBarcodeImage.GetNativeImage()
        {
            return GetBitmap();
        }
    }
}
