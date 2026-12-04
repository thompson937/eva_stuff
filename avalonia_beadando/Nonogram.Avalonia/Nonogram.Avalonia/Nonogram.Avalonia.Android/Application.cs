using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;

namespace Nonogram.Avalonia.Android
{
    [Application]
    public class Application : AvaloniaAndroidApplication<App>
    {
        protected Application(nint javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }

        protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
        {
            App.CreateView = () => new MainView();
            return base.CustomizeAppBuilder(builder);
        }
    }
}
