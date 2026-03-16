using System.Reflection;

namespace Emitter;


public sealed class CoreMetadataAssemblyResolver : MetadataAssemblyResolver
{
    private Assembly _coreAssembly;
    private Dictionary<string, Assembly> systemAssemblies = new();

    public override Assembly Resolve(MetadataLoadContext context, AssemblyName assemblyName)
    {
        string name = assemblyName.Name;
        Assembly assembly;

        if (name.Equals("mscorlib", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("System.Private.CoreLib", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("System.Runtime", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("netstandard", StringComparison.OrdinalIgnoreCase) ||
            // For interop attributes such as DllImport and Guid:
            name.Equals("System.Runtime.InteropServices", StringComparison.OrdinalIgnoreCase)
           )
        {
            if (_coreAssembly == null)
            {
                _coreAssembly = context.LoadFromStream(CreateStreamForCoreAssembly());
            }

            return _coreAssembly;
        }
        else if (name.StartsWith("System", StringComparison.OrdinalIgnoreCase))
        {
            if (systemAssemblies.TryGetValue(name, out assembly))
            {
                return assembly;
            }

            var packsRoot = GetCoreRefDir(out var tfm);
            string referencePath = Path.Combine(packsRoot, tfm, name + ".dll");
            assembly = context.LoadFromAssemblyPath(referencePath);
            systemAssemblies.Add(name, assembly);
            return assembly;
        }

        assembly = context.GetAssemblies().FirstOrDefault(x => x.GetName().Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        return assembly;
    }


    private static Stream CreateStreamForCoreAssembly()
    {
        var packsRoot = GetCoreRefDir(out var tfm);

        string referencePath = Path.Combine(packsRoot, tfm, "System.Runtime.dll");

        //Get System.Runtime and load it from there...
        return File.OpenRead(referencePath);
    }

    private static string GetCoreRefDir(out string tfm)
    {
        string packsRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "dotnet", "packs", "Microsoft.NETCore.App.Ref");

        tfm = string.Format(@"{0}.{1}.{2}\ref\net{0}.{1}", Environment.Version.Major,
            Environment.Version.Minor, Environment.Version.Build);
        return packsRoot;
    }
}