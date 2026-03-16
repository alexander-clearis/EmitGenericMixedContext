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
        //If type is typebuilder whe cannot load of from MLC, because the type is not yet created.
        if (type is TypeBuilder)
            return type;
        //Check if assembly is loaded in MLC, else load the assembly. 
        if (!context.GetAssemblies().Any(x => x.FullName == type.Assembly.FullName))
            //try load assembly by name then load by file
            try
            {
                var assembly = context.LoadFromAssemblyName(type.Assembly.GetName());
                return assembly.GetType(type.FullName);
            }
            catch (Exception ex)
            {
                context.LoadFromAssemblyPath(type.Assembly.Location);
            }

        return GetTypeFromMlcAssembly(type);
    }

    private Type? GetTypeFromMlcAssembly(Type type)
    {
        return context.GetAssemblies().First(x => x.FullName == type.Assembly.FullName).GetType(type.FullName);
    }

    public void Dispose()
    {
        context.Dispose();
    }
}