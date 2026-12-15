using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class StringTokenizerMoreTests
    {
        private static Token TokenizeOne(string text, bool hex = false, bool bin = false, bool decimals = false, bool ignoreWs = false)
        {
            var tok = new StringTokenizer(text) {
                RecognizeHex = hex,
                RecognizeBin = bin,
                RecognizeDecimals = decimals,
                IgnoreWhiteSpace = ignoreWs
            };
            return tok.Next();
        }

        [Test]
        public void Test_Numbers()
        {
            Token tk = TokenizeOne("12345");
            Assert.AreEqual(TokenKind.Number, tk.Kind);
            Assert.AreEqual(12345, tk.ValObj);

            tk = TokenizeOne("1.5", false, false, true);
            Assert.AreEqual(TokenKind.Number, tk.Kind);
            Assert.AreEqual(1.5, tk.ValObj);
        }

        [Test]
        public void Test_HexBin()
        {
            Token tk = TokenizeOne("0xFF", true);
            Assert.AreEqual(TokenKind.HexNumber, tk.Kind);
            Assert.AreEqual(255, tk.ValObj);

            tk = TokenizeOne("0b101", false, true);
            Assert.AreEqual(TokenKind.BinNumber, tk.Kind);
            Assert.AreEqual(5, tk.ValObj);
        }

        [Test]
        public void Test_WordsAndIdents()
        {
            Token tk = TokenizeOne("word");
            Assert.AreEqual(TokenKind.Word, tk.Kind);
            Assert.AreEqual("word", tk.Value);

            // by default digits do not continue a word ("abc" + separate number "123")
            tk = TokenizeOne("abc123");
            Assert.AreEqual(TokenKind.Word, tk.Kind);

            // with RecognizeIdents digits continue the word and make it an Ident
            var tok = new StringTokenizer("abc123") { RecognizeIdents = true };
            tk = tok.Next();
            Assert.AreEqual(TokenKind.Ident, tk.Kind);
            Assert.AreEqual("abc123", tk.Value);
        }

        [Test]
        public void Test_QuotedString()
        {
            var tok = new StringTokenizer("\"he said \"\"hi\"\" loud\"");
            Token tk = tok.Next();
            Assert.AreEqual(TokenKind.QuotedString, tk.Kind);
            // the token value keeps the quotes and the doubled quotes as-is
            Assert.AreEqual("\"he said \"\"hi\"\" loud\"", tk.Value);
        }

        [Test]
        public void Test_SymbolsAndEol()
        {
            var tok = new StringTokenizer("+ - = ;\n*") { IgnoreWhiteSpace = true };
            Token tk = tok.Next();
            Assert.AreEqual(TokenKind.Symbol, tk.Kind);
            Assert.AreEqual("+", tk.Value);

            tk = tok.Next();
            Assert.AreEqual(TokenKind.Symbol, tk.Kind);
            Assert.AreEqual("-", tk.Value);

            tk = tok.Next();
            Assert.AreEqual(TokenKind.Symbol, tk.Kind);
            Assert.AreEqual("=", tk.Value);

            tk = tok.Next();
            Assert.AreEqual(TokenKind.Symbol, tk.Kind);
            Assert.AreEqual(";", tk.Value);

            tk = tok.Next();
            Assert.AreEqual(TokenKind.EOL, tk.Kind);

            tk = tok.Next();
            Assert.AreEqual(TokenKind.Symbol, tk.Kind);
            Assert.AreEqual("*", tk.Value);
        }

        [Test]
        public void Test_LineColumn()
        {
            var tok = new StringTokenizer("a\r\nb");
            tok.Next();
            Token tk = tok.Next();
            Assert.AreEqual(TokenKind.EOL, tk.Kind);
            tk = tok.Next();
            Assert.AreEqual(2, tk.Line);
            Assert.AreEqual(1, tk.Column);
        }

        [Test]
        public void Test_GetRest()
        {
            var tok = new StringTokenizer("abc def");
            tok.Next();
            Assert.AreEqual(" def", tok.GetRest());
        }

        [Test]
        public void Test_RequireToken()
        {
            var tok = new StringTokenizer("abc");
            tok.Next();
            Assert.IsTrue(tok.RequireToken(TokenKind.Word));
        }

        // D10 fix: integer overflow of the accumulator is reported
        [Test]
        public void Test_LargeNumberOverflow()
        {
            Assert.Throws(typeof(OverflowException), () => { TokenizeOne("4000000000"); });
        }

        // D11 fix: Unicode (fullwidth) digits are not classified as number digits
        [Test]
        public void Test_FullwidthDigits()
        {
            Token tk = TokenizeOne("１２");
            Assert.AreNotEqual(TokenKind.Number, tk.Kind);
            Assert.AreNotEqual(TokenKind.HexNumber, tk.Kind);
        }

        // D12 fix: the EOF token carries no stale text
        [Test]
        public void Test_EofTokenValue()
        {
            var tok = new StringTokenizer("1 + 2   ");
            Token tk = tok.Next();
            while (tk.Kind != TokenKind.EOF) tk = tok.Next();
            Assert.AreEqual("", tk.Value);
        }

        [Test]
        public void Test_RequestInt()
        {
            var tok = new StringTokenizer("42");
            tok.Next();
            Assert.AreEqual(42, tok.RequestInt());

            tok = new StringTokenizer("x");
            tok.Next();
            Assert.Throws(typeof(Exception), () => { tok.RequestInt(); });
        }
    }
}
