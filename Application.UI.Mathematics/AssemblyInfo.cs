using System.Runtime.CompilerServices;
using System.Windows;

// Grants the test project access to the XAML-generated named controls (InputBox,
// ResultText, ResultFormula, FactorsList, SolutionsList, ...) which are emitted as
// internal fields, so integration tests can drive and inspect the window.
[assembly: InternalsVisibleTo("RW.Application.UI.Mathematics.Tests")]

[assembly: ThemeInfo(
    ResourceDictionaryLocation.None,            //where theme specific resource dictionaries are located
                                                //(used if a resource is not found in the page,
                                                // or application resource dictionaries)
    ResourceDictionaryLocation.SourceAssembly   //where the generic resource dictionary is located
                                                //(used if a resource is not found in the page,
                                                // app, or any theme specific resource dictionaries)
)]
