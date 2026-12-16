namespace Masasamjant.Text
{
    [TestClass]
    public class HtmlColorStringsUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Html_Named_Colors_Consistency()
        {
            var colors = HtmlColorStrings.GetNamedColors();

            foreach (var color in colors)
            {
                Assert.IsTrue(HtmlColorStrings.IsNamedColor(color.Value));
                Assert.IsNotNull(HtmlColorStrings.GetHexFromName(color.Value));
            }
        }

        [TestMethod]
        public void Test_Html_Hex_Colors_Consistency()
        {
            var colors = HtmlColorStrings.GetHexColors();
            foreach (var color in colors)
            {
                Assert.IsTrue(HtmlColorStrings.IsHexColor(color.Value, true));
                Assert.IsNotNull(HtmlColorStrings.GetNameFromHex(color.Value));
            }
        }

        [TestMethod]
        public void Test_IsNamedColor()
        {
            Assert.IsFalse(HtmlColorStrings.IsNamedColor(null!));
            Assert.IsFalse(HtmlColorStrings.IsNamedColor(string.Empty));
            Assert.IsFalse(HtmlColorStrings.IsNamedColor("  "));
            Assert.IsFalse(HtmlColorStrings.IsNamedColor("Pluto"));
            Assert.IsTrue(HtmlColorStrings.IsNamedColor("Red"));
            Assert.IsTrue(HtmlColorStrings.IsNamedColor("red"));
            Assert.IsTrue(HtmlColorStrings.IsNamedColor("RED"));
        }

        [TestMethod]
        public void Test_IsHexColor()
        {
            Assert.IsFalse(HtmlColorStrings.IsHexColor(null!));
            Assert.IsFalse(HtmlColorStrings.IsHexColor(string.Empty));
            Assert.IsFalse(HtmlColorStrings.IsHexColor("  "));
            Assert.IsFalse(HtmlColorStrings.IsHexColor(null!, true));
            Assert.IsFalse(HtmlColorStrings.IsHexColor(string.Empty, true));
            Assert.IsFalse(HtmlColorStrings.IsHexColor("  ", true));
            Assert.IsFalse(HtmlColorStrings.IsHexColor("#ABCDEF", true));
            Assert.IsTrue(HtmlColorStrings.IsHexColor("#ABCDEF", false));
            Assert.IsTrue(HtmlColorStrings.IsHexColor("#FFEBCD", true));
            Assert.IsTrue(HtmlColorStrings.IsHexColor("#FFEBCD", false));
        }

        [TestMethod]
        public void Test_GetHexFromName()
        {
            Assert.IsNull(HtmlColorStrings.GetHexFromName(null!));
            Assert.IsNull(HtmlColorStrings.GetHexFromName(string.Empty));
            Assert.IsNull(HtmlColorStrings.GetHexFromName("  "));
            Assert.IsNull(HtmlColorStrings.GetHexFromName("Pluto"));
            Assert.AreEqual("#FF0000", HtmlColorStrings.GetHexFromName("Red"));
            Assert.AreEqual("#FF0000", HtmlColorStrings.GetHexFromName("red"));
            Assert.AreEqual("#FF0000", HtmlColorStrings.GetHexFromName("RED"));
        }

        [TestMethod]
        public void Test_GetNameFromHex()
        {
            Assert.IsNull(HtmlColorStrings.GetNameFromHex(null!));
            Assert.IsNull(HtmlColorStrings.GetNameFromHex(string.Empty));
            Assert.IsNull(HtmlColorStrings.GetNameFromHex("  "));
            Assert.IsNull(HtmlColorStrings.GetNameFromHex("#ABCDEF"));
            Assert.AreEqual("Red", HtmlColorStrings.GetNameFromHex("#FF0000"));
        }
    }
}
