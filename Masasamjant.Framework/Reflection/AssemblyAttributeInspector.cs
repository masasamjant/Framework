using System.Reflection;
using System.Runtime.InteropServices;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Provides method to inspect custom attributes of assembly without actually loading the assembly.
    /// </summary>
    public sealed class AssemblyAttributeInspector : IDisposable
    {
        private MetadataLoadContext? metadataContext;
        private long disposed = 0L;

        /// <summary>
        /// Initializes new instance of the <see cref="AssemblyAttributeInspector"/> class.
        /// </summary>
        /// <param name="assemblyPath">The path to the assembly to inspect.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="assemblyPath"/> is <c>null</c>, empty, or consists only of white-space characters.</exception>
        public AssemblyAttributeInspector(string assemblyPath)
        {
            if (string.IsNullOrWhiteSpace(assemblyPath))
                throw new ArgumentNullException(nameof(assemblyPath), "Assembly path cannot be null, empty or only whitespace.");

            AssemblyPath = assemblyPath;
        }

        /// <summary>
        /// Finalizes current instance.
        /// </summary>
        ~AssemblyAttributeInspector()
        {
            Dispose(false);
        }

        /// <summary>
        /// Gets the assembly file path.
        /// </summary>
        public string AssemblyPath { get; }

        private bool IsDisposed => Interlocked.Read(ref disposed) != 0L;

        /// <summary>
        /// Gets custom attributes data of attributes applied to assembly.
        /// </summary>
        /// <returns>A read-only collection of custom attributes data of attributes applied to the assembly.</returns>
        /// <exception cref="FileNotFoundException">If file specified by <see cref="AssemblyPath"/> does not exist.</exception>
        /// <exception cref="ObjectDisposedException">If the current instance has been disposed.</exception>
        public IReadOnlyCollection<CustomAttributeData> GetCustomAttributes()
        {
            ObjectDisposedException.ThrowIf(IsDisposed, this);

            if (metadataContext == null)
                metadataContext = CreateMetadataLoadContext();

            var assembly = metadataContext.LoadFromAssemblyPath(AssemblyPath);
            var attributes = assembly.GetCustomAttributesData();
            return attributes.ToList().AsReadOnly();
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
                metadataContext?.Dispose();
                metadataContext = null;
            }
        }

        private MetadataLoadContext CreateMetadataLoadContext()
        {
            if (!File.Exists(AssemblyPath))
                throw new FileNotFoundException($"Assembly file '{AssemblyPath}' not found.", AssemblyPath);

            var runtimeDirectories = GetRuntimeDirectories();
            var runtimeAssemblies = GetRuntimeAssemblies(runtimeDirectories);

            if (!runtimeAssemblies.Contains(AssemblyPath, StringComparer.OrdinalIgnoreCase))
                runtimeAssemblies.Add(AssemblyPath);

            runtimeAssemblies = runtimeAssemblies
                .GroupBy(runtimeAssemblyPath => Path.GetFileName(runtimeAssemblyPath), StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .ToList();

            var resolver = new PathAssemblyResolver(runtimeAssemblies);
            return new MetadataLoadContext(resolver);
        }

        private IEnumerable<string> GetRuntimeDirectories()
        {
            return new List<string>()
            {
                RuntimeEnvironment.GetRuntimeDirectory(),
                AppDomain.CurrentDomain.BaseDirectory,
                Path.GetDirectoryName(Path.GetFullPath(AssemblyPath)) ?? string.Empty
            }.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct();
        }

        private static List<string> GetRuntimeAssemblies(IEnumerable<string> runtimeDirectories)
        {
            return runtimeDirectories.SelectMany(runtimeDirectory => Directory.EnumerateFiles(runtimeDirectory, "*.*")
                .Where(file => file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) || file.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                .ToList()).ToList();
        }
    }
}
