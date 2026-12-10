using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
namespace MCACS;

public class mcacs
{
    public (bool did_i_it,string message) Init(string path, List<string>? library,string assemblyname,bool block)
    {
        if (!File.Exists(path))
        {
            return (false, "[ERROR] Where Loading C# File!?");
        }
        var code = File.ReadAllText(path);
        var tree = CSharpSyntaxTree.ParseText(code);
        if (!tree.GetRoot().ChildNodes().Any())
        {
            return (false,"[Error] Significance of load is Null.");
        }
        var references = 
        AppDomain
        .CurrentDomain.GetAssemblies()
        .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
        .Select(a => MetadataReference.CreateFromFile(a.Location))
        .ToList();
        if (library != null)
        {
            references.AddRange(
                library
                .Where(File.Exists)
                .Select(lib => MetadataReference.CreateFromFile(lib))
            );
        }
        var compiler = CSharpCompilation.Create(
            assemblyname,
            [tree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );
        using var memsys = new MemoryStream();
        var result = compiler.Emit(memsys);
        if (!result.Success)
        {
            var d = result.Diagnostics.First(d => d.Severity == DiagnosticSeverity.Error || d.IsWarningAsError);
            int line = d.Location.GetLineSpan().StartLinePosition.Line+1;

            return (false,$"[{d.Id}] Code is bad also, You're gonna write \"1 letter of fail\" at log. by the way, Is this your failed? line:{line}");
        }
        return (true, "[Success] You did it!!! also, You're gonna write \"1 letter of success\" at log. by the way, what's your name?");
    }
    public mcacs(string path, string logpath = "./mcacs.log", List<string>? library = null,string assemblyname = "no_name", bool block = true,List<string>? extraBlock = null)
    {
        string message = Init(path,library,assemblyname,block).message;
        File.AppendAllText(logpath,message+"\n");
    }
    
}
