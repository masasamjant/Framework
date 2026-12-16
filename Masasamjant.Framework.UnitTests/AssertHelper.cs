using Masasamjant.Reflection;

namespace Masasamjant
{
    internal static class AssertHelper
    {
        public static void AssertParameterDescriptors(IParameterDescriptor expected, IParameterDescriptor actual)
        {
            Assert.IsTrue(DefaultParameterDescriptorEqualityComparer.Instance.Equals(expected, actual));
        }
    }
}
