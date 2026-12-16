namespace Masasamjant.Reflection
{
    [TestClass]
    public class MethodDescriptorUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            var calc = new Calc();
            var targetType = calc.GetType();
            var methodInfo = targetType.GetMethod("Sum");
            var descriptor1 = new MethodDescriptor(methodInfo!, targetType);
            Assert.AreEqual(typeof(int), descriptor1.MemberType);
            Assert.AreEqual("Sum", descriptor1.MemberName);
            Assert.IsTrue(ReferenceEquals(methodInfo, descriptor1.Member));
            Assert.IsTrue(descriptor1.CanRead);
            Assert.IsTrue(descriptor1.CanWrite);
            Assert.AreEqual(MemberKind.Method, descriptor1.MemberKind);
            Assert.IsTrue(descriptor1.IsInstanceMember);

            methodInfo = targetType.GetMethod("IsPositive");
            var descriptor2 = new MethodDescriptor(methodInfo!, targetType);
            Assert.AreEqual(typeof(bool), descriptor2.MemberType);
            Assert.AreEqual("IsPositive", descriptor2.MemberName);
            Assert.IsTrue(ReferenceEquals(methodInfo, descriptor2.Member));
            Assert.IsTrue(descriptor2.CanRead);
            Assert.IsTrue(descriptor2.CanWrite);
            Assert.AreEqual(MemberKind.Method, descriptor2.MemberKind);
            Assert.IsFalse(descriptor2.IsInstanceMember);

            Assert.ThrowsException<ArgumentNullException>(() => new MethodDescriptor(null!, targetType));
            Assert.ThrowsException<ArgumentNullException>(() => new MethodDescriptor(methodInfo!, null!));
            Assert.ThrowsException<ArgumentException>(() => new MethodDescriptor(methodInfo!, typeof(string)));
        }

        [TestMethod]
        public void Test_Equals()
        {
            var calc = new Calc();
            var targetType = calc.GetType();
            var methodInfo = targetType.GetMethod("Sum");
            var descriptor1 = new MethodDescriptor(methodInfo!, targetType);
            var descriptor2 = new MethodDescriptor(methodInfo!, targetType);
            Assert.IsTrue(descriptor1.Equals(descriptor2));

            methodInfo = targetType.GetMethod("IsPositive");
            var descriptor3 = new MethodDescriptor(methodInfo!, targetType);
            Assert.IsFalse(descriptor1.Equals(descriptor3));
        }

        [TestMethod]
        public void Test_GetHashCode()
        {
            var calc = new Calc();
            var targetType = calc.GetType();
            var methodInfo = targetType.GetMethod("Sum");
            var descriptor1 = new MethodDescriptor(methodInfo!, targetType);
            var descriptor2 = new MethodDescriptor(methodInfo!, targetType);
            Assert.AreEqual(descriptor1.GetHashCode(), descriptor2.GetHashCode());
        }

        [TestMethod]
        public void Test_GetParameters()
        {
            var calc = new Calc();
            var targetType = calc.GetType();
            var methodInfo = targetType.GetMethod("Parameterless");
            var descriptor = new MethodDescriptor(methodInfo!, targetType);
            var parameters = descriptor.GetParameters();
            Assert.AreEqual(1, parameters.Count);
            var parameter = parameters.First();
            Assert.AreEqual(typeof(int), parameter.ParameterType);
            Assert.IsNull(parameter.ParameterName);
            Assert.IsTrue(parameter.IsReturnParameter);

            methodInfo = targetType.GetMethod("Sum");
            descriptor = new MethodDescriptor(methodInfo!, targetType);
            parameters = descriptor.GetParameters();
            Assert.AreEqual(3, parameters.Count);
            var param1 = new ParameterDescriptor(methodInfo!.GetParameters()[0]);
            var param2 = new ParameterDescriptor(methodInfo!.GetParameters()[1]);
            var returnParam = parameters.First();
            Assert.AreEqual(typeof(int), returnParam.ParameterType);
            Assert.IsNull(returnParam.ParameterName);
            Assert.IsTrue(returnParam.IsReturnParameter);
            AssertHelper.AssertParameterDescriptors(param1, parameters.Skip(1).Take(1).First());
            AssertHelper.AssertParameterDescriptors(param2, parameters.Skip(2).Take(1).First());
        }

        private class Calc
        {
            public int Sum(int x, int y)
            {
                return x + y;
            }

            public static bool IsPositive(int x)
            {
                return x >= 0;
            }

            public static int Parameterless()
            {
                return 0;
            }
        }
    }
}
