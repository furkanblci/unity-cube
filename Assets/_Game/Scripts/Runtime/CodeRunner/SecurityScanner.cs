using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnityLearn.CodeRunner
{
    /// <summary>
    /// Oyuncu kodunu derlemeden ÖNCE sözdizimi düzeyinde tarar ve
    /// tehlikeli API kullanımlarını engeller. İlk savunma hattı budur;
    /// ikincisi, derlemeye yalnızca izinli assembly referanslarının verilmesidir.
    /// </summary>
    public static class SecurityScanner
    {
        // Yasaklı namespace/tip kökleri. Ad tam eşleşme ya da "kök." öneki olarak aranır.
        private static readonly string[] ForbiddenRoots =
        {
            "System.IO",
            "System.Net",
            "System.Reflection",
            "System.Diagnostics",
            "System.Runtime",
            "System.Threading",
            "System.AppDomain",
            "System.Activator",
            "System.Environment",
            "System.GC",
            "Microsoft",
            "UnityEditor",
            "UnityEngine.Networking",
            "UnityEngine.Windows",
            "UnityLearn.CodeRunner",
        };

        // Yalın (namespace'siz) kullanımda da yasak olan tanımlayıcılar.
        private static readonly HashSet<string> ForbiddenIdentifiers = new HashSet<string>
        {
            "AppDomain", "Activator", "Environment", "Process", "ProcessStartInfo",
            "File", "FileInfo", "Directory", "DirectoryInfo", "FileStream", "StreamWriter", "StreamReader",
            "WebClient", "HttpClient", "Socket", "TcpClient", "UdpClient",
            "Thread", "ThreadPool", "Task", "Assembly", "MethodInfo", "DllImport", "Marshal",
            "GC", "Guard", "GuardException",
        };

        public static List<SecurityViolation> Scan(SyntaxTree tree)
        {
            var violations = new List<SecurityViolation>();
            var root = tree.GetRoot();

            foreach (var node in root.DescendantNodesAndSelf())
            {
                switch (node)
                {
                    case UsingDirectiveSyntax usingDirective:
                        CheckName(usingDirective.Name?.ToString(), usingDirective, violations);
                        break;

                    case QualifiedNameSyntax qualified:
                        CheckName(qualified.ToString(), qualified, violations);
                        break;

                    case MemberAccessExpressionSyntax memberAccess:
                        CheckName(memberAccess.ToString(), memberAccess, violations);
                        break;

                    case IdentifierNameSyntax identifier:
                        if (ForbiddenIdentifiers.Contains(identifier.Identifier.ValueText))
                            Add(violations, identifier, identifier.Identifier.ValueText);
                        break;

                    // unsafe, extern ve pointer kullanımı tamamen kapalı.
                    case UnsafeStatementSyntax _:
                        Add(violations, node, "unsafe");
                        break;
                    case PointerTypeSyntax _:
                        Add(violations, node, "pointer");
                        break;
                }
            }

            return violations;
        }

        private static void CheckName(string name, SyntaxNode node, List<SecurityViolation> violations)
        {
            if (string.IsNullOrEmpty(name)) return;

            // "global::" önekini normalize et.
            if (name.StartsWith("global::")) name = name.Substring(8);

            foreach (var root in ForbiddenRoots)
            {
                if (name == root || name.StartsWith(root + "."))
                {
                    Add(violations, node, root);
                    return;
                }
            }
        }

        private static void Add(List<SecurityViolation> violations, SyntaxNode node, string what)
        {
            var line = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
            violations.Add(new SecurityViolation
            {
                Line = line,
                Api = what,
                Message = $"Satır {line}: '{what}' bu oyunda kullanılamaz. " +
                          "Görevler için yalnızca UnityEngine ve temel C# özellikleri yeterli."
            });
        }
    }

    public struct SecurityViolation
    {
        public int Line;
        public string Api;
        public string Message;
    }
}
