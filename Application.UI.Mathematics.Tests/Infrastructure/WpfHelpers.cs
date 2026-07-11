using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace RW.Application.UI.Mathematics.Tests.Infrastructure
{
    /// <summary>Small utilities for driving a window's logical tree from a test.</summary>
    internal static class WpfHelpers
    {
        /// <summary>
        /// Find a <see cref="Button"/> by its (string) Content anywhere in the logical tree
        /// and raise its Click routed event — the same handler a real click would invoke.
        /// No visual realization (Show/Measure) is required.
        /// </summary>
        public static void ClickButton(DependencyObject root, string content)
        {
            var button = FindButton(root, content)
                ?? throw new Xunit.Sdk.XunitException($"Button with content '{content}' was not found.");

            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, button));
        }

        private static Button? FindButton(DependencyObject node, string content)
        {
            if (node is Button b && b.Content as string == content)
                return b;

            foreach (var child in LogicalTreeHelper.GetChildren(node).OfType<DependencyObject>())
            {
                var found = FindButton(child, content);
                if (found is not null)
                    return found;
            }
            return null;
        }
    }
}
