using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
namespace MCACS;

public class mcacs
{
    public Assembly? assembly { get; set; } = null /*0x00*/;
    public (bool did_i_it,string message, Assembly? assembly) Init(string path, List<string>? library,string assemblyname,bool block)
    {
        /*
         File Check
         */
        if (!File.Exists(path))
        {
            return (false, "[ERROR] Where Loading C# File!?",null);
        }
        var code = File.ReadAllText(path);
        var tree = CSharpSyntaxTree.ParseText(code);
        /*
         Significanse check
         */
        if (!tree.GetRoot().ChildNodes().Any())
        {
            return (false,"[ERROR] Significance of load is Null.",null);
        }
        /*
         references check
         */
        List<MetadataReference> LSL /*Loading Standard Library*/ =
            (AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string ?? "")
            .Split(Path.PathSeparator)
            .Where(path => !string.IsNullOrWhiteSpace(path) && File.Exists(path))
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToList();
        var references = 
        AppDomain
        .CurrentDomain.GetAssemblies()
        .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
        .Select(a => (MetadataReference)MetadataReference.CreateFromFile(a.Location))
        .ToList();
        references.AddRange(LSL);
        if (library != null)
        {
            references.AddRange(
                library
                .Where(File.Exists)
                .Select(lib => MetadataReference.CreateFromFile(lib))
            );
        }
        /*
         compiler create
         */
        var compiler = CSharpCompilation.Create(
            assemblyname,
            [tree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );
        /*
         memory system
         */
        using var memsys = new MemoryStream();
        /*
         Error Check
        */
        var result = compiler.Emit(memsys);
        if (!result.Success)
        {
            var d = result.Diagnostics.First(d => d.Severity == DiagnosticSeverity.Error || d.IsWarningAsError);
            int line = d.Location.GetLineSpan().StartLinePosition.Line+1;

            return (false,$"[{d.Id}] Code is bad also, You're gonna write \"1 letter of fail\" at log. by the way, Is this your failed? line:{line}",null);
        }
        byte[] bytes = memsys.ToArray();
        Assembly asm = Assembly.Load(bytes);
        return (true, "[Success] You did it!!! also, You're gonna write \"1 letter of success\" at log. by the way, what's your name?",asm);
    }
    public mcacs(string path, string logpath = "./mcacs.log", List<string>? library = null,string assemblyname = "no_name", bool block = true,List<string>? extraBlock = null)
    {
        var InitData = Init(path, library, assemblyname, block);
        string message = InitData.message;
        File.AppendAllText(logpath,message+"\n");
        if (InitData.did_i_it != false)
        {
            assembly = InitData.assembly;
        }
    }
    public bool /*did_i_it*/ Run()
    {
        if (assembly is null)
        {
            return false;
        }
        var entpoint = assembly.EntryPoint; /*entry point*/
        if (entpoint is null)
        {
            return false;
        }
        switch (entpoint.GetParameters().Length)
        {
            case 1:
                
                break;
            case 0:

                break;
        } 
    }
}
