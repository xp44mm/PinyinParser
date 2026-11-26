namespace PinyinParser

open System.IO
open System.Text
open Xunit
open FSharp.xUnit
open FSharp.Idioms.Literal
open FSharp.LexYacc
open FSharp.LexYacc.Bootstrap

type PinyinLexerTest(output: ITestOutputHelper) as this =
    let name =
        let x = this.GetType().Name
        x.Substring(0, x.Length - "Test".Length)

    let srcPath =
        Path.Combine(__SOURCE_DIRECTORY__, "pinyin.fslex")
    let text = File.ReadAllText(srcPath, Encoding.UTF8)

    [<Fact>] // (Skip="掠过生成")
    member _.``生成``() =
        let printer = FslexFilePrinter.forChar text
        let src = printer.print()
        output.WriteLine(src)

        let path = Path.Combine(Dir.master, name + ".fs")
        File.WriteAllText(path, src, Encoding.UTF8)
        output.WriteLine($"output:\r\n{path}")

        ()
