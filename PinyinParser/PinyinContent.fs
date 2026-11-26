namespace PinyinParser

open System
open System.Text
open System.Collections.Generic
open FSharp.LexYacc

type PinyinContent = {
    content: string
    pinyin: Dictionary<int, string>

} with

    static member parse(input: string) =
        let iter = LexicalIterator.forChar input

        let sb = StringBuilder()
        let dict = Dictionary<int, string>()

        PinyinLexerTailer.tokenize iter
        |> Seq.iteri(fun i chars ->
            sb.Append chars.Head |> ignore
            match chars.Tail with
            | [] -> ()
            | _ :: chars ->
                let s =
                    chars
                    |> List.take(chars.Length - 1)
                    |> List.toArray
                    |> System.String
                dict.Add(i, s)
        )
        { content = sb.ToString(); pinyin = dict }

    member this.serialize() =
        let len =
            this.pinyin.Values
            |> Seq.sumBy(fun s -> s.Length + 2)
            |> (+) this.content.Length

        let sb = StringBuilder(len)

        for i = 0 to this.content.Length - 1 do
            match this.pinyin.TryGetValue(i) with
            | true, pinyin -> sb.Append(this.content.[i]).Append('[').Append(pinyin).Append(']')
            | false, _ -> sb.Append(this.content.[i])
            |> ignore

        sb.ToString()
