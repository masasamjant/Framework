namespace Masasamjant.Text
{
    [TestClass]
    public class HtmlNamedColorStringUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new HtmlNamedColorString(null!));
            Assert.ThrowsException<ArgumentNullException>(() => new HtmlNamedColorString(""));
            Assert.ThrowsException<ArgumentNullException>(() => new HtmlNamedColorString("  "));
            Assert.ThrowsException<ArgumentException>(() => new HtmlNamedColorString("Pluto"));
            var color = new HtmlNamedColorString("red");
            Assert.AreEqual("red", color.Value);
            color = new HtmlNamedColorString("RED");
            Assert.AreEqual("red", color.Value);
        }

        [TestMethod]
        public void Test_IsHtmlNamedColorString()
        {
            Assert.IsFalse(HtmlNamedColorString.IsHtmlNamedColorString(null));
            Assert.IsFalse(HtmlNamedColorString.IsHtmlNamedColorString(""));
            Assert.IsFalse(HtmlNamedColorString.IsHtmlNamedColorString("  "));
            Assert.IsFalse(HtmlNamedColorString.IsHtmlNamedColorString("Pluto"));
            Assert.IsTrue(HtmlNamedColorString.IsHtmlNamedColorString("red"));
            Assert.IsTrue(HtmlNamedColorString.IsHtmlNamedColorString("RED"));
        }

        [TestMethod]
        public void Test_Equals()
        {
            var color1 = new HtmlNamedColorString("red");
            var color2 = new HtmlNamedColorString("RED");
            var color3 = new HtmlNamedColorString("blue");
            Assert.IsTrue(color1.Equals(color2));
            Assert.IsFalse(color1.Equals(color3));
            Assert.IsFalse(color1.Equals(null));
            Assert.IsFalse(color1.Equals(DateTime.Now));
            Assert.IsTrue(color1 == color2);
            Assert.IsFalse(color1 == color3);
            Assert.IsFalse(color1 != color2);
            Assert.IsTrue(color1 != color3);
        }

        [TestMethod]
        public void Test_GetHashCode()
        {
            var color1 = new HtmlNamedColorString("red");
            var color2 = new HtmlNamedColorString("RED");
            Assert.AreEqual(color1.GetHashCode(), color2.GetHashCode());
        }

        [TestMethod]
        public void Test_ToString()
        {
            var color = new HtmlNamedColorString("red");
            Assert.AreEqual("red", color.ToString());
        }

        [TestMethod]
        public void Test_ToHexColorString()
        {
            var color = new HtmlNamedColorString("red");
            var hexColor = color.ToHexColor();
            Assert.AreEqual("#FF0000", hexColor.Value);
        }

        [TestMethod]
        public void Test_ImplicitConversion()
        {
            HtmlNamedColorString? color = null;
            string? s = color;
            Assert.IsNull(s);
            color = new HtmlNamedColorString("red");
            s = color;
            Assert.AreEqual("red", s);
        }
    }
}
