using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Canducci.Slug.Test
{
    [TestClass]
    public class UnitTestSlug
    {
        [TestMethod]
        public void TestSlugTextValue()
        {
            Assert.AreEqual("fulvio-cezar-canducci-dias", "Fúlvio Cezar Canducci Dias".ToSlug());
            Assert.AreEqual("friend-souza", "Friend Sôuza".ToSlug());
        }

        [TestMethod]
        public void TestNullAndEmptyValuesReturnEmptySlug()
        {
            string nullText = null;

            Assert.AreEqual(String.Empty, nullText.ToSlug());
            Assert.AreEqual(String.Empty, String.Empty.ToSlug());
            Assert.AreEqual(String.Empty, "   \t\r\n ".ToSlug());
        }

        [TestMethod]
        public void TestTextWithOnlyPunctuationOrSymbolsReturnsEmptySlug()
        {
            Assert.AreEqual(String.Empty, "... !!! -- __".ToSlug());
            Assert.AreEqual(String.Empty, "😀🎉".ToSlug());
        }

        [TestMethod]
        public void TestRepeatedAndBoundaryHyphensAreNormalized()
        {
            Assert.AreEqual("my-slug", "- -My--slug- -".ToSlug());
            Assert.AreEqual("normal", "___normal___".ToSlug());
        }

        [TestMethod]
        public void TestMixedWhitespaceAndSeparatorsBecomeHyphens()
        {
            Assert.AreEqual("ola-mundo-2026-novo", "  Olá\t__Mundo//2026 && Novo  ".ToSlug());
            Assert.AreEqual("one-two-three", "one...two___three".ToSlug());
        }

        [TestMethod]
        public void TestLigaturesAndSpecialLatinCharactersAreTransliterated()
        {
            Assert.AreEqual("aegir-oeuvre-strasse-lodz", "Ægir œuvre Straße Łódź".ToSlug());
            Assert.AreEqual("don-take-izmir", "Doñ Tâke İzmir".ToSlug());
        }

        [TestMethod]
        public void TestNonLatinUnicodeIsPreserved()
        {
            Assert.AreEqual("привет-мир", "Привет мир".ToSlug());
            Assert.AreEqual("東京-cafe", "東京 Cafe".ToSlug());
            Assert.AreEqual("γεια-κοσμος", "Γειά κόσμος".ToSlug());
        }

        [TestMethod]
        public void TestEmojiAndVariationMarksAreRemoved()
        {
            Assert.AreEqual("amor-amigo", "Amor 😍 amigo".ToSlug());
            Assert.AreEqual("produto-novo", "Produto\uFE0F novo".ToSlug());
        }

        [TestMethod]
        public void TestSlugExtensionLengthStopsAtWordBoundary()
        {
            Assert.AreEqual("friend-item", "Friend Item 45 Friend".ToSlug(11));
            Assert.AreEqual("product-source", "product source main".ToSlug(15));
            Assert.AreEqual("alpha", "Alpha beta gamma".ToSlug(8));
        }

        [TestMethod]
        public void TestLengthShorterThanFirstWordUsesSafeCharacterLimit()
        {
            string result = "Superlongvalue beta".ToSlug(8);

            Assert.AreEqual("superlon", result);
            Assert.IsTrue(result.Length <= 8);
        }

        [TestMethod]
        public void TestZeroLengthMeansUnlimited()
        {
            Assert.AreEqual("friend-item-45-friend", "Friend Item 45 Friend".ToSlug(0));
        }

        [TestMethod]
        public void TestNegativeLengthThrows()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => "Friend".ToSlug(-1));
        }

        [TestMethod]
        public void TestNumbersRemainInSlug()
        {
            Assert.AreEqual("friend-item-45-friend", "Friend Item 45 Friend".ToSlug());
        }

        [TestMethod]
        public void TestAmpersandAndSlashDoNotJoinWords()
        {
            Assert.AreEqual("c-sharp-dot-net", "C# Sharp _ & / Dot.NET".ToSlug());
        }
    }
}
