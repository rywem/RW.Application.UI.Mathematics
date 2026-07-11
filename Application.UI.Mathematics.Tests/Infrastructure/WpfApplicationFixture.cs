using System;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace RW.Application.UI.Mathematics.Tests.Infrastructure
{
    /// <summary>
    /// Hosts a single STA thread running a WPF <see cref="Dispatcher"/> with an initialized
    /// <see cref="App"/> (so <c>Application.Current.Resources</c> holds the theme styles that
    /// MainWindow's XAML resolves via StaticResource).
    ///
    /// All UI objects must be created and inspected on this one thread because WPF
    /// <c>DispatcherObject</c>s have thread affinity — marshal test bodies through
    /// <see cref="Run{T}"/> / <see cref="Run(Action)"/>.
    /// </summary>
    public sealed class WpfApplicationFixture : IDisposable
    {
        private readonly Thread _thread;
        private readonly ManualResetEventSlim _ready = new(false);
        private Dispatcher _dispatcher = null!;

        public WpfApplicationFixture()
        {
            _thread = new Thread(() =>
            {
                _dispatcher = Dispatcher.CurrentDispatcher;

                // Exactly one Application may exist per process; create it here so its
                // resource dictionary is owned by this dispatcher thread.
                if (System.Windows.Application.Current is null)
                {
                    var app = new App();
                    app.InitializeComponent(); // loads App.xaml (theme resources)
                }

                _ready.Set();
                Dispatcher.Run();
            })
            {
                IsBackground = true,
                Name = "WpfTestUiThread"
            };

            _thread.SetApartmentState(ApartmentState.STA);
            _thread.Start();
            _ready.Wait();
        }

        /// <summary>Run a function on the UI thread and return its result (exceptions propagate).</summary>
        public T Run<T>(Func<T> func) => _dispatcher.Invoke(func);

        /// <summary>Run an action on the UI thread (exceptions propagate).</summary>
        public void Run(Action action) => _dispatcher.Invoke(action);

        public void Dispose()
        {
            _dispatcher?.InvokeShutdown();
            _thread.Join(TimeSpan.FromSeconds(5));
            _ready.Dispose();
        }
    }

    /// <summary>Shares one <see cref="WpfApplicationFixture"/> across every UI integration test.</summary>
    [CollectionDefinition(Name)]
    public sealed class WpfCollection : ICollectionFixture<WpfApplicationFixture>
    {
        public const string Name = "WPF UI";
    }
}
