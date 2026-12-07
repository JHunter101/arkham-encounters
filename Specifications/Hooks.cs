using Bunit;
using Reqnroll.BoDi;

namespace Specifications;

[Binding]
public sealed class Hooks(IObjectContainer container)
{
    [BeforeScenario]
    public void BeforeScenario()
    {
        var blazorTestContext = new BlazorTestContext();

        BunitServiceProvider services = blazorTestContext.BunitContext.Services;

        blazorTestContext.BunitContext.JSInterop.Mode = JSRuntimeMode.Loose;

        container.RegisterInstanceAs(blazorTestContext);
    }

    [AfterScenario]
    public static void AfterScenario(BlazorTestContext context)
        => context.Dispose();
}