namespace Masasamjant.Reflection
{
    [TestClass]
    public class DefaultParameterDescriptorEqualityComparerUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Equals()
        {
            var comparer = DefaultParameterDescriptorEqualityComparer.Instance;
            var x = new ParameterDescriptorStub("param1", typeof(int), true, true, false, true, false, 10);
            Assert.IsTrue(comparer.Equals(x, new ParameterDescriptorStub("param1", typeof(int), true, true, false, true, false, 10)));
            Assert.IsFalse(comparer.Equals(x, new ParameterDescriptorStub("param2", typeof(int), true, true, false, true, false, 10)));
            Assert.IsFalse(comparer.Equals(x, new ParameterDescriptorStub("param1", typeof(long), true, true, false, true, false, 10)));
            Assert.IsFalse(comparer.Equals(x, new ParameterDescriptorStub("param1", typeof(int), false, true, false, true, false, 10)));
            Assert.IsFalse(comparer.Equals(x, new ParameterDescriptorStub("param1", typeof(int), true, false, false, true, false, 10)));
            Assert.IsFalse(comparer.Equals(x, new ParameterDescriptorStub("param1", typeof(int), true, true, true, true, false, 10)));
            Assert.IsFalse(comparer.Equals(x, new ParameterDescriptorStub("param1", typeof(int), true, true, false, false, false, 10)));
            Assert.IsFalse(comparer.Equals(x, new ParameterDescriptorStub("param1", typeof(int), true, true, false, true, true, 10)));
            Assert.IsFalse(comparer.Equals(x, new ParameterDescriptorStub("param1", typeof(int), true, true, false, true, false, 1)));
        }

        [TestMethod]
        public void Test_GetHashCode()
        {
            var comparer = DefaultParameterDescriptorEqualityComparer.Instance;
            var x = new ParameterDescriptorStub("param1", typeof(int), true, true, false, true, false, 10);
            var y = new ParameterDescriptorStub("param1", typeof(int), true, true, false, true, false, 10);
            var cx = comparer.GetHashCode(x);
            var cy = comparer.GetHashCode(y);
            Assert.AreEqual(cx, cy);
        }

        private class ParameterDescriptorStub : IParameterDescriptor
        {
            private readonly object? defaultValue;
            
            public ParameterDescriptorStub(string? parameterName, Type parameterType, bool isOptionalParameter, bool hasDefaultValue, bool isOutParameter, bool isInParameter, bool isReturnParameter, object? defaultValue)
            {
                ParameterName = parameterName;
                ParameterType = parameterType;
                IsOptionalParameter = isOptionalParameter;
                HasDefaultValue = hasDefaultValue;
                IsOutParameter = isOutParameter;
                IsInParameter = isInParameter;
                IsReturnParameter = isReturnParameter;
                this.defaultValue = defaultValue;
            }

            public string? ParameterName { get; }

            public Type ParameterType { get; }

            public bool IsOptionalParameter { get; }

            public bool HasDefaultValue { get; }

            public bool IsOutParameter { get; }

            public bool IsInParameter { get; }

            public bool IsReturnParameter { get; }

            public object? GetDefaultValue()
            {
                if (!HasDefaultValue)
                    throw new InvalidOperationException("Parameter does not have a default value.");

                return defaultValue;
            }
        }
    }
}
