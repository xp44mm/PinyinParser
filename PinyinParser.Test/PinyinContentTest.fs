namespace PinyinParser

open Xunit
open FSharp.xUnit
open FSharp.Idioms.Literal
open System.IO
open System.Text
open FSharp.LexYacc
open FSharp.Idioms
open System.Collections.Generic

type PinyinContentTest(output: ITestOutputHelper) =

    [<Theory>]
    [<Natural(count = 1)>]
    member _.``test``(i: int) =
        let rows = [
            "这[zhe4]是一[yi1]个人。"
        ]

        //output.WriteLine($"rows.Length = {rows.Length}")

        let input = rows.[i]
        output.WriteLine(stringify input)

        let y = PinyinContent.parse input

        // 计算预分配的长度
        let preallocatedLength = 
            y.pinyin.Values
            |> Seq.sumBy (fun s -> s.Length + 2)
            |> (+) y.content.Length

        output.WriteLine(y.content)
        let mp = y.pinyin |> Map.fromInterface |> Map.toList
        output.WriteLine(stringify mp)
        let result = y.serialize()
        output.WriteLine(result)
        Should.equal input result

        // 验证长度
        Assert.Equal(preallocatedLength, input.Length)
