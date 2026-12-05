using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

if (args.Length != 1)
{
    Console.Error.WriteLine("usage: TypeRefCheck <assembly>");
    return 2;
}

using var stream = File.OpenRead(Path.GetFullPath(args[0]));
using var pe = new PEReader(stream);
var metadata = pe.GetMetadataReader();
foreach (var handle in metadata.TypeReferences)
{
    var type = metadata.GetTypeReference(handle);
    var ns = metadata.GetString(type.Namespace);
    var name = metadata.GetString(type.Name);
    Console.WriteLine(string.IsNullOrEmpty(ns) ? name : $"{ns}.{name}");
}

return 0;
