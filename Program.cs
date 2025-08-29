using System;
using System.Reflection;
using System.Reflection.Emit;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Terminal.Gui.App;
using Terminal.Gui.Views;

class Program
{
    static void Main()
    {
        string temp = Path.GetTempPath();

        // 1️⃣ Create the helper assembly that will be missing at runtime
        string helperPath = Path.Combine(temp, "Helper.dll");
        var helperCode = "public class MissingBase {}";
        var helperCompilation = CSharpCompilation.Create("Helper",
            new[] { CSharpSyntaxTree.ParseText(helperCode) },
            new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) },
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        helperCompilation.Emit(helperPath);

        // 2️⃣ Create the main assembly referencing Helper.dll
        string mainPath = Path.Combine(temp, "Bad.dll");
        var mainCode = "public class X : MissingBase {}";
        var mainCompilation = CSharpCompilation.Create("Bad",
            new[] { CSharpSyntaxTree.ParseText(mainCode) },
            new[]
            {
                MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
                MetadataReference.CreateFromFile(helperPath)
            },
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        mainCompilation.Emit(mainPath);

        // 3️⃣ Delete Helper.dll so it is missing at runtime
        File.Delete(helperPath);

        // 4️⃣ Load Bad.dll
        var asm = Assembly.LoadFrom(mainPath);


        Application.Init(null, "v2");

        Application.Run(new Toplevel());

        Application.Shutdown();
    }
}
