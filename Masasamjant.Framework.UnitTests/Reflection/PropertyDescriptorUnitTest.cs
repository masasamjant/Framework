namespace Masasamjant.Reflection
{
    [TestClass]
    public class PropertyDescriptorUnitTest : UnitTest
    {
        [TestInitialize]
        public void Initialize()
        {
            PropertyContainer.Static = 10;
        }

        [TestMethod]
        public void Test_Constructor()
        {
            var foo = new PropertyContainer();
            var targetType = foo.GetType();
            var property = targetType.GetProperty(nameof(PropertyContainer.Instance));

            var descriptor1 = new PropertyDescriptor(property!, targetType);
            Assert.AreEqual(typeof(int), descriptor1.MemberType);
            Assert.IsTrue(ReferenceEquals(property, descriptor1.Member));
            Assert.IsTrue(descriptor1.CanRead);
            Assert.IsTrue(descriptor1.CanWrite);
            Assert.AreEqual(MemberKind.Property, descriptor1.MemberKind);
            Assert.IsTrue(descriptor1.IsInstanceMember);
            Assert.AreEqual(targetType, descriptor1.TargetType);
            Assert.AreEqual("Instance", descriptor1.MemberName);

            property = targetType.GetProperty(nameof(PropertyContainer.Static));
            var descriptor2 = new PropertyDescriptor(property!, targetType);
            Assert.AreEqual(typeof(int), descriptor2.MemberType);
            Assert.IsTrue(ReferenceEquals(property, descriptor2.Member));
            Assert.IsTrue(descriptor2.CanRead);
            Assert.IsTrue(descriptor2.CanWrite);
            Assert.AreEqual(MemberKind.Property, descriptor2.MemberKind);
            Assert.IsFalse(descriptor2.IsInstanceMember);
            Assert.AreEqual(targetType, descriptor2.TargetType);
            Assert.AreEqual("Static", descriptor2.MemberName);

            property = targetType.GetProperty(nameof(PropertyContainer.StaticReadOnly));
            var descriptor3 = new PropertyDescriptor(property!, targetType);
            Assert.AreEqual(typeof(int), descriptor3.MemberType);
            Assert.IsTrue(ReferenceEquals(property, descriptor3.Member));
            Assert.IsTrue(descriptor3.CanRead);
            Assert.IsFalse(descriptor3.CanWrite);
            Assert.AreEqual(MemberKind.Property, descriptor3.MemberKind);
            Assert.IsFalse(descriptor3.IsInstanceMember);
            Assert.AreEqual(targetType, descriptor3.TargetType);
            Assert.AreEqual("StaticReadOnly", descriptor3.MemberName);

            property = targetType.GetProperty(nameof(PropertyContainer.ReadOnly));
            var descriptor4 = new PropertyDescriptor(property!, targetType);
            Assert.AreEqual(typeof(int), descriptor4.MemberType);
            Assert.IsTrue(ReferenceEquals(property, descriptor4.Member));
            Assert.IsTrue(descriptor4.CanRead);
            Assert.IsFalse(descriptor4.CanWrite);
            Assert.AreEqual(MemberKind.Property, descriptor4.MemberKind);
            Assert.IsTrue(descriptor4.IsInstanceMember);
            Assert.AreEqual(targetType, descriptor4.TargetType);
            Assert.AreEqual("ReadOnly", descriptor4.MemberName);

            property = targetType.GetProperty(nameof(PropertyContainer.WriteOnly));
            var descriptor5 = new PropertyDescriptor(property!, targetType);
            Assert.AreEqual(typeof(int), descriptor5.MemberType);
            Assert.IsTrue(ReferenceEquals(property, descriptor5.Member));
            Assert.IsFalse(descriptor5.CanRead);
            Assert.IsTrue(descriptor5.CanWrite);
            Assert.AreEqual(MemberKind.Property, descriptor5.MemberKind);
            Assert.IsTrue(descriptor5.IsInstanceMember);
            Assert.AreEqual(targetType, descriptor5.TargetType);
            Assert.AreEqual("WriteOnly", descriptor5.MemberName);

            Assert.ThrowsException<ArgumentNullException>(() => new PropertyDescriptor(null!, targetType));
            Assert.ThrowsException<ArgumentNullException>(() => new PropertyDescriptor(targetType.GetProperty(nameof(PropertyContainer.Instance))!, null!));
            Assert.ThrowsException<ArgumentException>(() => new PropertyDescriptor(targetType.GetProperty(nameof(PropertyContainer.Instance))!, typeof(string)));
        }

        [TestMethod]
        public void Test_Equals()
        {
            var targetType = typeof(PropertyContainer);
            var property = targetType.GetProperty(nameof(PropertyContainer.Instance));
            var descriptor1 = new PropertyDescriptor(property!, targetType);
            Assert.IsFalse(descriptor1.Equals(null));
            Assert.IsFalse(descriptor1.Equals(new object()));
            
            var descriptor2 = new PropertyDescriptor(property!, targetType);
            Assert.IsTrue(descriptor1.Equals(descriptor2));
            
            var descriptor3 = new PropertyDescriptor(targetType.GetProperty(nameof(PropertyContainer.Static))!, targetType);
            Assert.IsFalse(descriptor1.Equals(descriptor3));

            var descriptor4 = new PropertyDescriptor(targetType.GetProperty(nameof(PropertyContainer.StaticReadOnly))!, targetType);
            Assert.IsFalse(descriptor1.Equals(descriptor4));

            var descriptor5 = new PropertyDescriptor(targetType.GetProperty(nameof(PropertyContainer.ReadOnly))!, targetType);
            Assert.IsFalse(descriptor1.Equals(descriptor5));

            var descriptor6 = new PropertyDescriptor(targetType.GetProperty(nameof(PropertyContainer.WriteOnly))!, targetType);
            Assert.IsFalse(descriptor1.Equals(descriptor6));
        }

        [TestMethod]
        public void Test_GetHashCode()
        {
            var targetType = typeof(PropertyContainer);
            var property = targetType.GetProperty(nameof(PropertyContainer.Instance));
            var descriptor1 = new PropertyDescriptor(property!, targetType);
            var descriptor2 = new PropertyDescriptor(property!, targetType);
            Assert.AreEqual(descriptor1.GetHashCode(), descriptor2.GetHashCode());
        }

        [TestMethod]
        public void Test_GetParameters()
        {
            var targetType = typeof(DateTime);
            var property = targetType.GetProperty(nameof(DateTime.Day));
            var descriptor = new PropertyDescriptor(property!, targetType);
            var parameters = descriptor.GetParameters();
            Assert.AreEqual(0, parameters.Count);

            targetType = typeof(List<DateTime>);
            property = targetType.GetProperty("Item");
            descriptor = new PropertyDescriptor(property!, targetType);
            parameters = descriptor.GetParameters();
            Assert.AreEqual(1, parameters.Count);
            var excected = new ParameterDescriptor(targetType.GetProperty("Item")!.GetIndexParameters()[0]);
            var actual = parameters.First();
            AssertHelper.AssertParameterDescriptors(excected, actual);
        }

        private class PropertyContainer
        {
            private static readonly int staticReadOnly = 10;
        
            private readonly int readOnly = 10;

            private int writeOnly;

            private static int staticField = 10;

            private int instanceField = 10;

            public static int StaticReadOnly => staticReadOnly;

            public int ReadOnly => readOnly;

            public int WriteOnly { set => writeOnly = value; }

            public static int Static { get => staticField; set => staticField = value; }
        
            public int Instance { get => instanceField; set => instanceField = value; }

            public int GetWriteOnly() => writeOnly;
        }
    }
}
