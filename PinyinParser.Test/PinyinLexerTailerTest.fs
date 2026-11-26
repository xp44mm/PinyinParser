namespace PinyinParser

open Xunit
open FSharp.xUnit
open FSharp.Idioms.Literal
open System.IO
open System.Text
open FSharp.LexYacc
open FSharp.Idioms
open System.Collections.Generic

type PinyinLexerTailerTest(output: ITestOutputHelper) =

    [<Theory>]
    [<Natural(count = 1)>]
    member _.``test``(i: int) =
        let rows = [
            "这[zhe4]是一[yi1]个人。"
        ]

        //output.WriteLine($"rows.Length = {rows.Length}")

        let input = rows.[i]
        output.WriteLine(stringify input)

        let iter = LexicalIterator.forChar input

        let sb = StringBuilder()
        let dict = Dictionary<int,string>()

        //let y = 
        PinyinLexerTailer.tokenize iter
        |> Seq.iteri(fun i chars ->
            sb.Append chars.Head |> ignore
            match chars.Tail with
            | [] -> ()
            | _ :: chars ->
                let s = chars |> List.take (chars.Length-1) |> Array.ofList |> System.String
                dict.Add(i,s)
        )

        output.WriteLine(sb.ToString() )
        output.WriteLine(dict |> Map.fromInterface |> Map.toList |> stringify )

        //Should.equal e y
