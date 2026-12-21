using System;
using System.IO;
using System.Threading;
class P { static void Main(string[] a) { File.WriteAllText(@"C:\OpenCode\mp-tools\audit\scratch\opera-stub-launched.txt", string.Join(" ", a)); Thread.Sleep(4000); } }
