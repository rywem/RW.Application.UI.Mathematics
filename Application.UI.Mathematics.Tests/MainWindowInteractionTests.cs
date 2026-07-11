using System.Collections;
using System.Linq;
using System.Windows;
using RW.Application.UI.Mathematics.Tests.Infrastructure;

namespace RW.Application.UI.Mathematics.Tests
{
    /// <summary>
    /// Integration tests that construct the real <see cref="MainWindow"/>, type into the
    /// input box, raise real button-click events and assert on the resulting control state.
    /// Everything runs on the shared WPF UI thread via <see cref="WpfApplicationFixture"/>.
    /// </summary>
    [Collection(WpfCollection.Name)]
    public class MainWindowInteractionTests
    {
        private readonly WpfApplicationFixture _ui;

        public MainWindowInteractionTests(WpfApplicationFixture ui) => _ui = ui;

        /// <summary>Build a window, set input/variable, click an operation, and read it back.</summary>
        private (string result, string latex, bool statusShown, string[] solutions, string[] factors)
            Operate(string input, string button, string? variable = null)
        {
            return _ui.Run(() =>
            {
                var window = new MainWindow();
                window.InputBox.Text = input;
                if (variable is not null)
                    window.VariableBox.Text = variable;

                WpfHelpers.ClickButton(window, button);

                return (
                    window.ResultText.Text,
                    window.ResultFormula.Formula ?? string.Empty,
                    window.StatusBlock.Visibility == Visibility.Visible,
                    Items(window.SolutionsList.ItemsSource),
                    Items(window.FactorsList.ItemsSource));
            });
        }

        private static string[] Items(IEnumerable? source) =>
            source?.Cast<object>().Select(o => o?.ToString() ?? string.Empty).ToArray() ?? System.Array.Empty<string>();

        // ---------------------------------------------------------------- Factor

        [Fact]
        public void Factor_ProducesFactoredProduct_AndFactorList()
        {
            var (result, latex, statusShown, _, factors) = Operate("x^2 - 5x + 6", "Factor");

            Assert.False(statusShown);
            Assert.Contains("(x - 2)", result);
            Assert.Contains("(x - 3)", result);
            Assert.False(string.IsNullOrWhiteSpace(latex));

            Assert.Contains("x - 2", factors);
            Assert.Contains("x - 3", factors);
        }

        // ---------------------------------------------------------------- Solve

        [Fact]
        public void Solve_PopulatesSolutionsList()
        {
            var (result, _, statusShown, solutions, _) = Operate("x^2 - 4 = 0", "Solve");

            Assert.False(statusShown);
            Assert.Contains("2", result);
            // Numbered like "x₁ = 2", "x₂ = -2"; assert the roots appear.
            Assert.Contains(solutions, s => s.Contains("2") && !s.Contains("-2"));
            Assert.Contains(solutions, s => s.Contains("-2"));
        }

        [Fact]
        public void Solve_RespectsVariableBox()
        {
            var (result, _, statusShown, solutions, _) = Operate("y^2 - 9 = 0", "Solve", variable: "y");

            Assert.False(statusShown);
            Assert.StartsWith("y", solutions.First());
            Assert.Contains("3", result);
        }

        // ---------------------------------------------------------------- Simplify / Expand

        [Fact]
        public void Simplify_CombinesLikeTerms()
        {
            var (result, _, statusShown, _, _) = Operate("2x + 3x - 1", "Simplify");
            Assert.False(statusShown);
            Assert.Equal("5x-1", result.Replace(" ", "").Replace("*", ""));
        }

        [Fact]
        public void Expand_MultipliesOutBinomial()
        {
            var (result, _, statusShown, _, _) = Operate("(x + 1)^2", "Expand");
            Assert.False(statusShown);
            var normalized = result.Replace(" ", "").Replace("*", "");
            Assert.Contains("x^2", normalized);
            Assert.Contains("2x", normalized);
        }

        // ---------------------------------------------------------------- Differentiate / Evaluate

        [Fact]
        public void Differentiate_PowerRule()
        {
            var (result, _, statusShown, _, _) = Operate("x^3", "d/dx");
            Assert.False(statusShown);
            Assert.Equal("3x^2", result.Replace(" ", "").Replace("*", ""));
        }

        [Fact]
        public void Evaluate_ClosedForm()
        {
            var (result, _, statusShown, _, _) = Operate("2^10 + 1", "Evaluate");
            Assert.False(statusShown);
            Assert.Equal("1025", result.Replace(" ", ""));
        }

        // ---------------------------------------------------------------- Error handling

        [Fact]
        public void InvalidInput_ShowsStatus_AndDash()
        {
            var (result, latex, statusShown, _, _) = Operate("x +/ )(", "Simplify");

            Assert.True(statusShown);
            Assert.Equal("—", result);
            Assert.Equal(string.Empty, latex);
        }

        [Fact]
        public void SwitchingOperations_ClearsPreviousSolutions()
        {
            // Solve first (populates solutions), then Simplify on the same window must hide them.
            _ui.Run(() =>
            {
                var window = new MainWindow();
                window.InputBox.Text = "x^2 - 4 = 0";
                WpfHelpers.ClickButton(window, "Solve");
                Assert.Equal(Visibility.Visible, window.SolutionsList.Visibility);

                window.InputBox.Text = "2x + 1";
                WpfHelpers.ClickButton(window, "Simplify");
                Assert.Equal(Visibility.Collapsed, window.SolutionsList.Visibility);
            });
        }
    }
}
