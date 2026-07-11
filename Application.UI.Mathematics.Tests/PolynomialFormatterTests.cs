using System.Collections.Generic;
using System.Linq;
using RW.Application.UI.Mathematics.Formatting;
using RW.Library.Mathematics.Polynomials;

namespace RW.Application.UI.Mathematics.Tests
{
    /// <summary>
    /// Pure unit tests for the UI's display formatter. These need no WPF thread, so they
    /// run as ordinary facts and form the bulk of the UI project's coverage.
    /// </summary>
    public class PolynomialFormatterTests
    {
        private static Polynomial P(string expr) => Polynomial.Parse(expr);

        // --- single polynomial: plain text ----------------------------------

        [Theory]
        [InlineData("x^2 - 5x + 6", "x^2 - 5x + 6")]
        [InlineData("x - 2", "x - 2")]                 // unit coefficient suppressed
        [InlineData("-x - 3", "-x - 3")]               // leading negative, unit coeff
        [InlineData("2x + 5", "2x + 5")]
        [InlineData("6", "6")]                         // pure constant
        [InlineData("-4", "-4")]
        [InlineData("x^2", "x^2")]
        public void ToDisplay_FormatsPolynomial(string input, string expected)
        {
            Assert.Equal(expected, PolynomialFormatter.ToDisplay(P(input)));
        }

        [Fact]
        public void ToDisplay_ZeroPolynomial_IsZero()
        {
            // x - x collapses to the empty polynomial.
            Assert.Equal("0", PolynomialFormatter.ToDisplay(P("x - x")));
        }

        [Fact]
        public void ToDisplay_OrdersByDescendingDegree()
        {
            Assert.Equal("x^3 - 2x^2 + x - 7", PolynomialFormatter.ToDisplay(P("x - 2x^2 + x^3 - 7")));
        }

        // --- single polynomial: LaTeX ---------------------------------------

        [Theory]
        [InlineData("x^2 - 5x + 6", "x^{2} - 5x + 6")] // exponents become ^{n}
        [InlineData("x - 2", "x - 2")]
        [InlineData("2x^3 + 1", "2x^{3} + 1")]
        public void ToLatex_UsesBraceExponents(string input, string expected)
        {
            Assert.Equal(expected, PolynomialFormatter.ToLatex(P(input)));
        }

        // --- factor products -------------------------------------------------

        [Fact]
        public void FactorsToDisplay_WrapsEachFactorInParens()
        {
            var factors = new List<Polynomial> { P("x - 2"), P("x - 3") };
            Assert.Equal("(x - 2)(x - 3)", PolynomialFormatter.FactorsToDisplay(factors));
        }

        [Fact]
        public void FactorsToDisplay_ConstantFactor_HasNoParens()
        {
            // A leading integer multiplier reads as "2(x - 1)(x + 1)".
            var factors = new List<Polynomial> { P("2"), P("x - 1"), P("x + 1") };
            Assert.Equal("2(x - 1)(x + 1)", PolynomialFormatter.FactorsToDisplay(factors));
        }

        [Fact]
        public void FactorsToDisplay_EmptyList_IsZero()
        {
            Assert.Equal("0", PolynomialFormatter.FactorsToDisplay(new List<Polynomial>()));
        }

        [Fact]
        public void FactorsToLatex_UsesLeftRightDelimiters()
        {
            var factors = new List<Polynomial> { P("x - 2"), P("x - 3") };
            Assert.Equal(@"\left(x - 2\right)\left(x - 3\right)", PolynomialFormatter.FactorsToLatex(factors));
        }

        [Fact]
        public void FactorsToLatex_ConstantFactor_HasNoDelimiters()
        {
            var factors = new List<Polynomial> { P("3"), P("x + 1") };
            Assert.Equal(@"3\left(x + 1\right)", PolynomialFormatter.FactorsToLatex(factors));
        }

        // --- formatting real factorizer output (order-independent) ----------

        [Theory]
        [InlineData("x^2 - 5x + 6", new[] { "x - 2", "x - 3" })]
        [InlineData("6x^2 + 11x - 10", new[] { "3x - 2", "2x + 5" })]
        [InlineData("x^3 - 6x^2 + 11x - 6", new[] { "x - 1", "x - 2", "x - 3" })]
        public void ToDisplay_RendersEachRealFactor(string input, string[] expectedFactors)
        {
            var leaves = Flatten(PolynomialFactorization.Factorize(P(input)));
            var rendered = leaves.Select(PolynomialFormatter.ToDisplay).ToHashSet();

            Assert.Equal(expectedFactors.ToHashSet(), rendered);
        }

        private static List<Polynomial> Flatten(Factor factor)
        {
            var acc = new List<Polynomial>();
            void Collect(Factor n)
            {
                if (n.IsLeaf && n.Polynomial != null) { acc.Add(n.Polynomial); return; }
                foreach (var c in n.Children) Collect(c);
            }
            Collect(factor);
            return acc;
        }
    }
}
