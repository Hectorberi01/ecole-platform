using System.Reflection;

namespace BuildingBlocks.Web.Ports;

/// <summary>Proxy d'un port sans implémentation.</summary>
#pragma warning disable CA1852 // DispatchProxy exige un type non scellé.
public class ProxyPort : DispatchProxy
#pragma warning restore CA1852
{
    private Type _port = typeof(object);

    public static object Creer(Type port)
    {
        ArgumentNullException.ThrowIfNull(port);
        var proxy = Create(port, typeof(ProxyPort));
        ((ProxyPort)proxy)._port = port;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
        throw new NotImplementedException($"Port {_port.Name} non implémenté (appel {targetMethod?.Name}).");
}
