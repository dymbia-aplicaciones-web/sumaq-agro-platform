using System.Reflection;

namespace SharedIam.Verification;

public class Stub : DispatchProxy
{
    public Func<MethodInfo, object?[]?, object?> InvokeMethod { get; set; } = null!;
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) => InvokeMethod(targetMethod!, args);

    public static T For<T>(Func<MethodInfo, object?[]?, object?> invoke) where T : class
    {
        var proxy = Create<T, Stub>();
        ((Stub)(object)proxy).InvokeMethod = invoke;
        return proxy;
    }
}
