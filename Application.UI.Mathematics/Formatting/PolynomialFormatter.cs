using System.Collections.Generic;
using System.Linq;
using System.Text;
using RW.Library.Mathematics.Polynomials;

namespace RW.Application.UI.Mathematics.Formatting
{
    /// <summary>
    /// Renders <see cref="Polynomial"/>s and factor lists for display, both as plain
    /// human text ("2x - 3") and as LaTeX ("2x - 3", "x^{2}"). Unlike the raw
    /// <see cref="Polynomial.ToString"/>, coefficients of ±1 in front of a variable are
    /// suppressed so factors read like "(x - 2)" rather than "(1x - 2)".
    /// </summary>
    public static class PolynomialFormatter
    {
        /// <summary>Plain-text form of a single polynomial, e.g. "x^2 - 5x + 6".</summary>
        public static string ToDisplay(Polynomial polynomial) => Render(polynomial, latex: false);

        /// <summary>LaTeX form of a single polynomial, e.g. "x^{2} - 5x + 6".</summary>
        public static string ToLatex(Polynomial polynomial) => Render(polynomial, latex: true);

        /// <summary>Plain-text product of factors, e.g. "(x - 2)(x - 3)".</summary>
        public static string FactorsToDisplay(IReadOnlyList<Polynomial> factors)
            => JoinFactors(factors, latex: false);

        /// <summary>LaTeX product of factors, e.g. "\left(x - 2\right)\left(x - 3\right)".</summary>
        public static string FactorsToLatex(IReadOnlyList<Polynomial> factors)
            => JoinFactors(factors, latex: true);

        // ----------------------------------------------------------------- internals

        private static string JoinFactors(IReadOnlyList<Polynomial> factors, bool latex)
        {
            if (factors.Count == 0)
                return "0";

            var sb = new StringBuilder();
            foreach (var factor in factors)
            {
                bool isConstant = factor.Terms.All(t => t.Variables.Count == 0);
                string body = Render(factor, latex);

                if (isConstant)
                {
                    // A bare constant multiplier such as "2" or "-1" needs no parentheses.
                    sb.Append(body);
                }
                else if (latex)
                {
                    sb.Append("\\left(").Append(body).Append("\\right)");
                }
                else
                {
                    sb.Append('(').Append(body).Append(')');
                }
            }
            return sb.ToString();
        }

        private static string Render(Polynomial polynomial, bool latex)
        {
            // Order terms high-degree first for natural reading.
            var ordered = polynomial.Terms
                .OrderByDescending(t => t.Variables.Values.DefaultIfEmpty(0).Max())
                .ThenBy(Monomial.Signature, System.StringComparer.Ordinal)
                .ToList();

            if (ordered.Count == 0)
                return "0";

            var sb = new StringBuilder();
            for (int i = 0; i < ordered.Count; i++)
            {
                var term = ordered[i];
                int coefficient = term.Coefficient;

                if (i == 0)
                {
                    if (coefficient < 0) sb.Append('-');
                }
                else
                {
                    sb.Append(coefficient < 0 ? " - " : " + ");
                }

                sb.Append(RenderTermBody(System.Math.Abs(coefficient), term.Variables, latex));
            }
            return sb.ToString();
        }

        private static string RenderTermBody(int magnitude, IReadOnlyDictionary<string, int> variables, bool latex)
        {
            var vars = variables
                .OrderBy(kv => kv.Key, System.StringComparer.Ordinal)
                .Select(kv => RenderPower(kv.Key, kv.Value, latex));

            string varPart = string.Concat(vars);

            if (varPart.Length == 0)
                return magnitude.ToString();          // pure constant

            return magnitude == 1
                ? varPart                             // suppress the leading 1 (x, not 1x)
                : magnitude + varPart;                // 2x, 3xy^{2}, ...
        }

        private static string RenderPower(string name, int exponent, bool latex)
        {
            if (exponent == 1) return name;
            return latex ? $"{name}^{{{exponent}}}" : $"{name}^{exponent}";
        }
    }
}
