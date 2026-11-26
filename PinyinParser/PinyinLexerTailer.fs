module PinyinParser.PinyinLexerTailer

open FSharp.LexYacc

open System
open System.Text
open System.Collections.Generic

/// 分析*.fslex文件
let tokenize (iter: LexicalIterator<char * int>) =
    let actions = PinyinLexer.actions

    let tryNext = PinyinLexer.anal.getIterator iter

    let rec loop () = seq {
        match tryNext() with
        | None -> ()
        | Some(rule_id, buff) ->
            let action = actions.[rule_id]
            let tok = action buff
            yield tok
            yield! loop()
    }
    loop()

/// int = int char char的编码
let getContentAndPinyin (iter: LexicalIterator<char * int>) =
    let sb = StringBuilder()
    let dict = Dictionary<int, string>()

    tokenize iter
    |> Seq.iteri(fun i chars ->
        sb.Append chars.Head |> ignore
        match chars.Tail with
        | [] -> ()
        | _ :: chars ->
            let s =
                chars
                |> List.take(chars.Length - 1)
                |> Array.ofList
                |> System.String
            dict.Add(i, s)
    )
    sb.ToString(), dict
