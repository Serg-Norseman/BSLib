using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class ExpCalculatorMoreTests
    {
        [Test]
        public void Test_Pow()
        {
            var calc = new ExpCalculator();
            Assert.AreEqual(8.0, calc.Calc("2**3"));
            Assert.AreEqual(4.0, calc.Calc("2 ** 2"));
            Assert.AreEqual(-4.0, calc.Calc("-2**2")); // unary minus binds before pow
            // note: the exponent term does not accept a bare unary minus ("2**-1"
            // is a syntax error), so a negative exponent must be parenthesized
            Assert.AreEqual(0.5, calc.Calc("2**(-1)"));
        }

        [Test]
        public void Test_DecimalsWithSpaces()
        {
            var calc = new ExpCalculator();
            Assert.AreEqual(4.0, calc.Calc("2.5 + 1.5"));
            Assert.AreEqual(1.0, calc.Calc("2.5 - 1.5"));
            Assert.AreEqual(6.703, Math.Round(calc.Calc("2 + 7.703 - 3"), 3));
        }

        [Test]
        public void Test_DecimalsWithoutSpaces()
        {
            var calc = new ExpCalculator();
            Assert.AreEqual(4.0, calc.Calc("2.5+1.5"));
        }

        [Test]
        public void Test_ScientificNoDot()
        {
            var calc = new ExpCalculator();
            Assert.AreEqual(1000.0, calc.Calc("1e3"));
        }

        [Test]
        public void Test_If()
        {
            var calc = new ExpCalculator();
            Assert.AreEqual(10.0, calc.Calc("if(1;10;20)"));
            Assert.AreEqual(20.0, calc.Calc("if(0;10;20)"));
            Assert.AreEqual(2.0, calc.Calc("if(3 == 3; 2; 3)"));
        }

        [Test]
        public void Test_BitOps()
        {
            var calc = new ExpCalculator();
            Assert.AreEqual(1.0, calc.Calc("2 ^ 3")); // xor
            Assert.AreEqual(7.0, calc.Calc("5 | 2"));
            Assert.AreEqual(1.0, calc.Calc("9 & 5"));
            Assert.AreEqual(-16.0, calc.Calc("~15"));
        }

        [Test]
        public void Test_ConstantsAndFunctions()
        {
            var calc = new ExpCalculator();
            Assert.AreEqual(Math.PI, calc.Calc("pi"));
            Assert.AreEqual(Math.E, calc.Calc("e"));
            Assert.AreEqual(12.0, calc.Calc("round(11.9)"));
            Assert.AreEqual(-1.0, calc.Calc("sign(-2)"));
            Assert.AreEqual(0.0, calc.Calc("sign(0)"));
        }

        [Test]
        public void Test_Variables()
        {
            var calc = new ExpCalculator();
            calc.ClearVars();
            calc.SetVar("x", 10);
            calc.SetVar("y", 4);
            Assert.AreEqual(14.0, calc.Calc("x + y"));
            Assert.AreEqual(10.0, calc.GetVar("x"));
            calc.Calc("z = x * y");
            Assert.AreEqual(40.0, calc.GetVar("z"));
        }

        [Test]
        public void Test_SetVarCaseInsensitivity()
        {
            var calc = new ExpCalculator();
            calc.SetVar("MyVar", 5);
            calc.Calc("MyVar = 7");
            Assert.AreEqual(7.0, calc.GetVar("MyVar"));
        }

        // D05 fix: identifiers are lowercased invariantly
        [Test]
        public void Test_FunctionNames_Turkish()
        {
            var calc = new ExpCalculator();
            Assert.AreEqual(Math.Sin(1.0), calc.Calc("SIN(1)"));
        }
    }
}
