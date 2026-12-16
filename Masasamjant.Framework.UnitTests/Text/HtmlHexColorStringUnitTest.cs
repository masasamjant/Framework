using System;
using System.Collections.Generic;
using System.Text;

namespace Masasamjant.Text
{
    [TestClass]
    public class HtmlHexColorStringUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new HtmlHexColorString(null!));
            Assert.ThrowsException<ArgumentNullException>(() => new HtmlHexColorString(""));
            Assert.ThrowsException<ArgumentNullException>(() => new HtmlHexColorString("  "));
            Assert.ThrowsException<ArgumentException>(() => new HtmlHexColorString("#GGHHII"));
            var color = new HtmlHexColorString("#FF0000");
            Assert.AreEqual("#FF0000", color.Value);
            color = new HtmlHexColorString("#ff0000");
            Assert.AreEqual("#FF0000", color.Value);
        }

        [TestMethod]
        public void Test_IsHtmlHexColorString()
        {
            Assert.IsFalse(HtmlHexColorString.IsHtmlHexColorString(null));
            Assert.IsFalse(HtmlHexColorString.IsHtmlHexColorString(""));
            Assert.IsFalse(HtmlHexColorString.IsHtmlHexColorString("  "));
            Assert.IsFalse(HtmlHexColorString.IsHtmlHexColorString("#GGHHII"));
            Assert.IsTrue(HtmlHexColorString.IsHtmlHexColorString("#FF0000"));
            Assert.IsTrue(HtmlHexColorString.IsHtmlHexColorString("#ff0000"));
        }

        [TestMethod]
        public void Test_Equals()
        {
            var color1 = new HtmlHexColorString("#FF0000");
            var color2 = new HtmlHexColorString("#ff0000");
            var color3 = new HtmlHexColorString("#00FF00");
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
            var color1 = new HtmlHexColorString("#FF0000");
            var color2 = new HtmlHexColorString("#ff0000");
            Assert.AreEqual(color1.GetHashCode(), color2.GetHashCode());
        }

        [TestMethod]
        public void Test_ToString()
        {
            var color = new HtmlHexColorString("#FF0000");
            Assert.AreEqual("#FF0000", color.ToString());
        }

        [TestMethod]
        public void Test_ToNamedColor()
        {
            var namedColor = new HtmlHexColorString("#FF0000").ToNamedColor();
            Assert.IsNotNull(namedColor);
            Assert.AreEqual("red", namedColor!.Value);
        }

        [TestMethod]
        public void Test_ImplicitConversion()
        {
            HtmlHexColorString? color = null;
            string? colorString = color;
            Assert.IsNull(colorString);
            color = new HtmlHexColorString("#FF0000");
            colorString = color;
            Assert.AreEqual("#FF0000", colorString);
        }
    }
}
