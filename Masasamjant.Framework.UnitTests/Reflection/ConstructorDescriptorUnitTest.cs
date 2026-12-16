namespace Masasamjant.Reflection
{
    [TestClass]
    public class ConstructorDescriptorUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            var targetType = typeof(Foo);
            var staticConstructor = targetType.TypeInitializer;
            var staticConstructorDescriptor = new ConstructorDescriptor(staticConstructor!, targetType);
            Assert.AreEqual(targetType, staticConstructorDescriptor.TargetType);
            Assert.AreEqual(staticConstructor, staticConstructorDescriptor.Member);
            Assert.IsTrue(staticConstructorDescriptor.CanRead);
            Assert.IsTrue(staticConstructorDescriptor.CanWrite);
            Assert.AreEqual(MemberKind.Constructor, staticConstructorDescriptor.MemberKind);
            Assert.IsFalse(staticConstructorDescriptor.IsInstanceMember);
            var parameters = staticConstructorDescriptor.GetParameters();
            Assert.AreEqual(0, parameters.Count);

            var parameterlessConstructor = targetType.GetConstructor(Type.EmptyTypes);
            var parameterlessConstructorDescriptor = new ConstructorDescriptor(parameterlessConstructor!, targetType);
            Assert.AreEqual(targetType, parameterlessConstructorDescriptor.TargetType);
            Assert.AreEqual(parameterlessConstructor, parameterlessConstructorDescriptor.Member);
            Assert.IsTrue(parameterlessConstructorDescriptor.CanRead);
            Assert.IsTrue(parameterlessConstructorDescriptor.CanWrite);
            Assert.AreEqual(MemberKind.Constructor, parameterlessConstructorDescriptor.MemberKind);
            Assert.IsTrue(parameterlessConstructorDescriptor.IsInstanceMember);
            parameters = parameterlessConstructorDescriptor.GetParameters();
            Assert.AreEqual(0, parameters.Count);

            var parameterizedConstructor = targetType.GetConstructor(new Type[] { typeof(int), typeof(int) });
            var parameterizedConstructorDescriptor = new ConstructorDescriptor(parameterizedConstructor!, targetType);
            Assert.AreEqual(targetType, parameterizedConstructorDescriptor.TargetType);
            Assert.AreEqual(parameterizedConstructor, parameterizedConstructorDescriptor.Member);
            Assert.IsTrue(parameterizedConstructorDescriptor.CanRead);
            Assert.IsTrue(parameterizedConstructorDescriptor.CanWrite);
            Assert.AreEqual(MemberKind.Constructor, parameterizedConstructorDescriptor.MemberKind);
            Assert.IsTrue(parameterizedConstructorDescriptor.IsInstanceMember);
            parameters = parameterizedConstructorDescriptor.GetParameters();
            Assert.AreEqual(2, parameters.Count);
            AssertHelper.AssertParameterDescriptors(parameters.First(), new ParameterDescriptor(parameterizedConstructor!.GetParameters()[0]));
            AssertHelper.AssertParameterDescriptors(parameters.Last(), new ParameterDescriptor(parameterizedConstructor!.GetParameters()[1]));
        }

        private class Foo
        {
            static Foo()
            { }

            public Foo()
            { }

            public Foo(int x, int y)
            { }
        }
    }
}
