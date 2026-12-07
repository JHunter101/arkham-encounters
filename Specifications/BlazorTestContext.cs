using Bunit;
using Web.Client.Pages;

namespace Specifications;

public sealed class BlazorTestContext() : IDisposable
{
    public BunitContext BunitContext => field ??= new BunitContext();
    public IRenderedComponent<Home> RenderedPage => field ??= BunitContext.Render<Home>();

    public void Dispose() => BunitContext.Dispose();
}