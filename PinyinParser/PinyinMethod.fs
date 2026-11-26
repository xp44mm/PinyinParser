namespace PinyinParser

open System
open System.Text
open System.Collections.Generic
open FSharp.LexYacc

type PinyinMethod =
    | CapitalLetter
    | DoublePinyin
    | FullPinyin

    static member ofValue(i) =
        match i with
        | 0 -> CapitalLetter
        | 1 -> DoublePinyin
        | 2 -> FullPinyin
        | _ -> failwith "never"
