namespace Masasamjant.Reflection
{
    [TestClass]
    public class FieldDescriptorUnitTest : UnitTest
    {
        [TestInitialize]
        public void Initialize()
        {
            Fields.staticField = 10;
        }

        [TestMethod]
        public void Test_Constructor()
        {
            var foo = new Fields();
            var targetType = foo.GetType();
            var field = targetType.GetField(nameof(Fields.field));

            var descriptor1 = new FieldDescriptor(field!, targetType);
            Assert.AreEqual(typeof(int), descriptor1.MemberType);
            Assert.IsTrue(ReferenceEquals(field, descriptor1.Member));
            Assert.IsTrue(descriptor1.CanRead);
            Assert.IsTrue(descriptor1.CanWrite);
            Assert.AreEqual(MemberKind.Field, descriptor1.MemberKind);
            Assert.IsTrue(descriptor1.IsInstanceMember);
            Assert.AreEqual(targetType, descriptor1.TargetType);
            Assert.AreEqual("field", descriptor1.MemberName);
        
            field = targetType.GetField(nameof(Fields.staticField));
            var descriptor2 = new FieldDescriptor(field!, targetType);
            Assert.AreEqual(typeof(int), descriptor2.MemberType);
            Assert.IsTrue(ReferenceEquals(field, descriptor2.Member));
            Assert.IsTrue(descriptor2.CanRead);
            Assert.IsTrue(descriptor2.CanWrite);
            Assert.AreEqual(MemberKind.Field, descriptor2.MemberKind);
            Assert.IsFalse(descriptor2.IsInstanceMember);
            Assert.AreEqual(targetType, descriptor2.TargetType);
            Assert.AreEqual("staticField", descriptor2.MemberName);

            field = targetType.GetField(nameof(Fields.staticReadOnly));
            var descriptor3 = new FieldDescriptor(field!, targetType);
            Assert.AreEqual(typeof(int), descriptor3.MemberType);
            Assert.IsTrue(ReferenceEquals(field, descriptor3.Member));
            Assert.IsTrue(descriptor3.CanRead);
            Assert.IsFalse(descriptor3.CanWrite);
            Assert.AreEqual(MemberKind.Field, descriptor3.MemberKind);
            Assert.IsFalse(descriptor3.IsInstanceMember);
            Assert.AreEqual(targetType, descriptor3.TargetType);
            Assert.AreEqual("staticReadOnly", descriptor3.MemberName);

            field = targetType.GetField(nameof(Fields.readOnly));
            var descriptor4 = new FieldDescriptor(field!, targetType);
            Assert.AreEqual(typeof(int), descriptor4.MemberType);
            Assert.IsTrue(ReferenceEquals(field, descriptor4.Member));
            Assert.IsTrue(descriptor4.CanRead);
            Assert.IsFalse(descriptor4.CanWrite);
            Assert.AreEqual(MemberKind.Field, descriptor4.MemberKind);
            Assert.IsTrue(descriptor4.IsInstanceMember);
            Assert.AreEqual(targetType, descriptor4.TargetType);
            Assert.AreEqual("readOnly", descriptor4.MemberName);

            Assert.ThrowsException<ArgumentNullException>(() => new FieldDescriptor(null!, targetType));
            Assert.ThrowsException<ArgumentNullException>(() => new FieldDescriptor(targetType.GetField(nameof(Fields.field))!, null!));
            Assert.ThrowsException<ArgumentException>(() => new FieldDescriptor(targetType.GetField(nameof(Fields.field))!, typeof(string)));
        }

        [TestMethod]
        public void Test_GetParameters()
        {
            var targetType = typeof(Fields);
            var field = targetType.GetField(nameof(Fields.field));
            var descriptor = new FieldDescriptor(field!, targetType);
            Assert.ThrowsException<NotSupportedException>(() => descriptor.GetParameters());
        }

        [TestMethod]
        public void Test_Equals()
        {
            var targetType = typeof(Fields);
            var field = targetType.GetField(nameof(Fields.field));
            var descriptor1 = new FieldDescriptor(field!, targetType);
            Assert.IsFalse(descriptor1.Equals(null));
            Assert.IsFalse(descriptor1.Equals(new object()));

            var descriptor2 = new FieldDescriptor(field!, targetType);
            Assert.IsTrue(descriptor1.Equals(descriptor2));

            var descriptor3 = new FieldDescriptor(targetType.GetField(nameof(Fields.staticField))!, targetType);
            Assert.IsFalse(descriptor1.Equals(descriptor3));

            var descriptor4 = new FieldDescriptor(targetType.GetField(nameof(Fields.staticReadOnly))!, targetType);
            Assert.IsFalse(descriptor1.Equals(descriptor4));

            var descriptor5 = new FieldDescriptor(targetType.GetField(nameof(Fields.readOnly))!, targetType);
            Assert.IsFalse(descriptor1.Equals(descriptor5));
        }

        [TestMethod]
        public void Test_GetHashCode()
        {
            var targetType = typeof(Fields);
            var field = targetType.GetField(nameof(Fields.field));
            var descriptor1 = new FieldDescriptor(field!, targetType);
            var descriptor2 = new FieldDescriptor(field!, targetType);
            Assert.AreEqual(descriptor1.GetHashCode(), descriptor2.GetHashCode());
        }

        private class Fields
        {
            public static readonly int staticReadOnly = 10;
            public readonly int readOnly = 10;
            public static int staticField = 10;
            public int field = 10;
        }
    }
}
