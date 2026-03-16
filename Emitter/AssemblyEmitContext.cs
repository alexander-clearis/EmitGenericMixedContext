using System.Reflection;
using System.Reflection.Emit;

namespace Emitter;

public class AssemblyEmitContext : IDisposable
{
    private readonly MetadataLoadContext context;

    public AssemblyEmitContext(MetadataLoadContext context)
    {
        if (context is null)
            throw new ArgumentNullException(nameof(context));
        this.context = context;
    }

    public PersistedAssemblyBuilder CreatePersistedAssemblyBuilder(AssemblyName assemblyName)
    {
        return new PersistedAssemblyBuilder(assemblyName, context.CoreAssembly);
    }

    public Type GetMlcType<T>()
    {
        return GetMlcType(typeof(T));
    }

    public Type GetMlcType(Type type)
    {
        if (type is null)
            throw new ArgumentNullException(nameof(type));

        // If type is TypeBuilder we cannot load it from MLC, because the type is not yet created.
        if (type is TypeBuilder)
            return type;

        var assemblyName = type.Assembly.FullName;
        var mlcAssembly = context.GetAssemblies().FirstOrDefault(x => x.FullName == assemblyName);

        if (mlcAssembly is null)
        {
            try
            {
                mlcAssembly = context.LoadFromAssemblyName(type.Assembly.GetName());
            }
            catch
            {
                mlcAssembly = context.LoadFromAssemblyPath(type.Assembly.Location);
            }
        }

        return (mlcAssembly?.GetType(type.FullName!) ?? throw new InvalidOperationException($"Type {type.FullName} not found in MLC assembly {mlcAssembly?.FullName}"))!;
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            context.Dispose();
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}