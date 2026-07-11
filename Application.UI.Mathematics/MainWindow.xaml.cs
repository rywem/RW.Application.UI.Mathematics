using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using RW.Application.UI.Mathematics.Formatting;
using RW.Application.UI.Mathematics.GUI;
using RW.Library.Mathematics.Polynomials;
using RW.Service.Mathematics;
using RW.Service.Mathematics.Solvers;

namespace RW.Application.UI.Mathematics
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml.
    /// The window drives the AngouriMath-backed <see cref="AngouriMathService"/> for general
    /// algebra, and additionally shows the custom RW.Library.Mathematics exact integer
    /// factorization when the user factors a univariate polynomial.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly AngouriMathService _algebra = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        // ----------------------------------------------------------------- input

        private string Input => InputBox.Text?.Trim() ?? string.Empty;

        private string Variable =>
            string.IsNullOrWhiteSpace(VariableBox.Text) ? "x" : VariableBox.Text.Trim();

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                Simplify_Click(sender, e);
        }

        // ----------------------------------------------------------------- operations

        private void Simplify_Click(object sender, RoutedEventArgs e)
            => Run("SIMPLIFIED", _algebra.Simplify(Input));

        private void Expand_Click(object sender, RoutedEventArgs e)
            => Run("EXPANDED", _algebra.Expand(Input));

        private void Solve_Click(object sender, RoutedEventArgs e)
            => Run($"SOLVE FOR {Variable}", _algebra.Solve(Input, Variable));

        private void Differentiate_Click(object sender, RoutedEventArgs e)
            => Run($"d/d{Variable}", _algebra.Differentiate(Input, Variable));

        private void Integrate_Click(object sender, RoutedEventArgs e)
            => Run($"∫ d{Variable}", _algebra.Integrate(Input, Variable));

        private void Evaluate_Click(object sender, RoutedEventArgs e)
            => Run("VALUE", _algebra.Evaluate(Input));

        private void Factor_Click(object sender, RoutedEventArgs e)
        {
            // The custom RW.Library.Mathematics engine performs genuine polynomial
            // factorization (rational-root + synthetic division); AngouriMath's Factorize
            // leaves most quadratics untouched. Prefer the custom engine and fall back to
            // AngouriMath only for inputs it cannot handle (e.g. multivariate).
            try
            {
                var polynomial = Polynomial.Parse(Input);
                var factorTree = PolynomialFactorization.Factorize(polynomial);
                var factors = FlattenProductFactors(factorTree)
                    .Where(p => !IsUnitConstant(p))
                    .ToList();

                if (factors.Count == 0)
                    factors.Add(PolynomialExpansion.Expand(factorTree));

                OperationLabel.Text = "FACTORED";
                SetStatus(null);
                HideSolutions();
                ResultText.Text = PolynomialFormatter.FactorsToDisplay(factors);
                SetFormula(PolynomialFormatter.FactorsToLatex(factors));

                FactorsList.ItemsSource = factors.Select(PolynomialFormatter.ToDisplay).ToList();
            }
            catch (Exception)
            {
                // Not a univariate integer polynomial — let AngouriMath try.
                Run("FACTORED", _algebra.Factor(Input));
                FactorsList.ItemsSource = new[] { "(exact factorization only supports univariate integer polynomials)" };
            }
        }

        private static bool IsUnitConstant(Polynomial p) =>
            p.Terms.All(t => t.Variables.Count == 0) && p.Terms.Sum(t => t.Coefficient) == 1;

        // ----------------------------------------------------------------- rendering

        /// <summary>
        /// Push an <see cref="AlgebraResult"/> onto the result surface: LaTeX, plain text,
        /// solutions and error state.
        /// </summary>
        private void Run(string label, AlgebraResult result)
        {
            OperationLabel.Text = label;
            SetStatus(null);
            HideSolutions();

            if (!result.Success)
            {
                SetStatus(result.Error);
                ResultText.Text = "—";
                SetFormula(string.Empty);
                FactorsList.ItemsSource = null;
                return;
            }

            ResultText.Text = result.Result;
            SetFormula(result.Latex);

            if (result.Solutions.Count > 0)
            {
                SolutionsList.ItemsSource = result.Solutions
                    .Select((s, i) => $"{Variable}{ToSubscript(i + 1)} = {s}")
                    .ToList();
                SolutionsHeader.Visibility = Visibility.Visible;
                SolutionsList.Visibility = Visibility.Visible;
            }
        }

        private void SetFormula(string latex)
        {
            try
            {
                ResultFormula.Formula = string.IsNullOrWhiteSpace(latex) ? string.Empty : latex;
            }
            catch
            {
                // WpfMath could not render this particular LaTeX; the plain-text result still stands.
                ResultFormula.Formula = string.Empty;
            }
        }

        private void SetStatus(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                StatusBlock.Visibility = Visibility.Collapsed;
                StatusBlock.Text = string.Empty;
            }
            else
            {
                StatusBlock.Text = message;
                StatusBlock.Visibility = Visibility.Visible;
            }
        }

        private void HideSolutions()
        {
            SolutionsList.ItemsSource = null;
            SolutionsList.Visibility = Visibility.Collapsed;
            SolutionsHeader.Visibility = Visibility.Collapsed;
        }

        private static string ToSubscript(int n)
        {
            const string subscripts = "₀₁₂₃₄₅₆₇₈₉";
            return string.Concat(n.ToString().Select(c => subscripts[c - '0']));
        }

        // ----------------------------------------------------------------- windows

        private void OpenEquationPlotter_Click(object sender, RoutedEventArgs e)
        {
            var plotter = string.IsNullOrWhiteSpace(Input)
                ? new EquationPlotter()
                : new EquationPlotter(Input);
            plotter.Owner = this;
            plotter.Show();
        }

        private void OpenLaTeXExample_Click(object sender, RoutedEventArgs e)
        {
            var latex = new LaTeXExample { Owner = this };
            latex.Show();
        }

        // ----------------------------------------------------------------- polynomial helpers

        /// <summary>Flatten a factor tree into its multiplicative leaf polynomials.</summary>
        private static IEnumerable<Polynomial> FlattenProductFactors(Factor factor)
        {
            var leaves = new List<Polynomial>();
            Collect(factor, leaves);
            return leaves;

            static void Collect(Factor node, List<Polynomial> acc)
            {
                if (node.IsLeaf && node.Polynomial != null)
                {
                    acc.Add(node.Polynomial);
                    return;
                }
                foreach (var child in node.Children)
                    Collect(child, acc);
            }
        }
    }
}
