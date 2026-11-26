module PinyinParser.Pinyin

open System
open System.IO
open System.Text

// 定义声调字符与数字的映射
let toneMappings =
    [
        ('ā', 'a')
        ('á', 'a')
        ('ǎ', 'a')
        ('à', 'a')
        ('ē', 'e')
        ('é', 'e')
        ('ě', 'e')
        ('è', 'e')
        ('ī', 'i')
        ('í', 'i')
        ('ǐ', 'i')
        ('ì', 'i')
        ('ō', 'o')
        ('ó', 'o')
        ('ǒ', 'o')
        ('ò', 'o')
        ('ū', 'u')
        ('ú', 'u')
        ('ǔ', 'u')
        ('ù', 'u')
        ('ǖ', 'ü')
        ('ǘ', 'ü')
        ('ǚ', 'ü')
        ('ǜ', 'ü')
        ('Ā', 'A')
        ('Á', 'A')
        ('Ǎ', 'A')
        ('À', 'A')
        ('Ē', 'E')
        ('É', 'E')
        ('Ě', 'E')
        ('È', 'E')
        ('Ī', 'I')
        ('Í', 'I')
        ('Ǐ', 'I')
        ('Ì', 'I')
        ('Ō', 'O')
        ('Ó', 'O')
        ('Ǒ', 'O')
        ('Ò', 'O')
        ('Ū', 'U')
        ('Ú', 'U')
        ('Ǔ', 'U')
        ('Ù', 'U')
        ('Ǖ', 'Ü')
        ('Ǘ', 'Ü')
        ('Ǚ', 'Ü')
        ('Ǜ', 'Ü')
    ]
    |> Map.ofList

// 定义声调字符对应的声调数字
let toneNumbers =
    [
        ('ā', 1)
        ('á', 2)
        ('ǎ', 3)
        ('à', 4)
        ('ē', 1)
        ('é', 2)
        ('ě', 3)
        ('è', 4)
        ('ī', 1)
        ('í', 2)
        ('ǐ', 3)
        ('ì', 4)
        ('ō', 1)
        ('ó', 2)
        ('ǒ', 3)
        ('ò', 4)
        ('ū', 1)
        ('ú', 2)
        ('ǔ', 3)
        ('ù', 4)
        ('ǖ', 1)
        ('ǘ', 2)
        ('ǚ', 3)
        ('ǜ', 4)
        ('Ā', 1)
        ('Á', 2)
        ('Ǎ', 3)
        ('À', 4)
        ('Ē', 1)
        ('É', 2)
        ('Ě', 3)
        ('È', 4)
        ('Ī', 1)
        ('Í', 2)
        ('Ǐ', 3)
        ('Ì', 4)
        ('Ō', 1)
        ('Ó', 2)
        ('Ǒ', 3)
        ('Ò', 4)
        ('Ū', 1)
        ('Ú', 2)
        ('Ǔ', 3)
        ('Ù', 4)
        ('Ǖ', 1)
        ('Ǘ', 2)
        ('Ǚ', 3)
        ('Ǜ', 4)
    ]
    |> Map.ofList

let getTone (voice: string) =
    voice
    |> Seq.tryPick(fun c -> Map.tryFind c toneNumbers)
    |> Option.defaultValue 0

/// 转换成无声调的拼音
let getLetters (voice: string) =
    let sb = StringBuilder()
    for c in voice do
        let cc =
            match
                Map.tryFind c toneMappings
                |> Option.defaultValue c
            with
            | 'ü' -> 'v'
            | x -> x
        sb.Append(cc) |> ignore
    sb.ToString()

// 转换单个拼音
let convertPinyin (voice: string) =
    let tone = getTone voice
    let letters = getLetters voice

    // 如果没有找到声调，默认为轻声（第5声）
    if tone = 0 then
        letters
    else
        letters + string tone

/// 去掉声调获得全拼
let trimEndTone (pinyinWithTone: string) : string = pinyinWithTone.TrimEnd [| '0' .. '5' |]

/// 自然码双拼韵母映射表（v替代ü）
let vowelMap =
    Map [
        // 单韵母
        "a", "a"
        "e", "e"
        "i", "i"
        "o", "o"
        "u", "u"
        "v", "v" // 替代ü

        // 复韵母/鼻韵母
        "ai", "l"
        "an", "j"
        "ang", "h"
        "ao", "k"
        "ei", "z"
        "en", "f"
        "eng", "g"
        "er", "r"
        "ia", "w"
        "ian", "m"
        "iang", "d"
        "iao", "c"
        "ie", "x"
        "in", "n"
        "ing", "y"
        "iong", "s"
        "iu", "q"
        "ong", "s"
        "ou", "b"
        "ua", "w"
        "uai", "y"
        "uan", "r"
        "uang", "d"
        "ui", "v"
        "un", "p"
        "ue", "t"
        "uo", "o"
        "ve", "t" // 替代üe
        "vn", "p" // 替代ün
    ]

//全拼分割成声母和韵母
let divide (full: string) =
    let st = set [ 'a'; 'e'; 'i'; 'o'; 'u' ]
    if st.Contains full.[0] then
        "", full
    elif
        full.StartsWith("zh")
        || full.StartsWith("ch")
        || full.StartsWith("sh")
    then
        full.[0..1], full.[2..]
    else
        full.[0..0], full.[1..]

/// 根据全拼获取自然码双拼
let getDoublePinyin (full: string) : string =

    if full.Length = 1 then // a e o
        full + full
    elif full.Length = 2 then 
        full
    else
        let s, vowel = divide full
        if s.Length = 0 then
            vowel.Substring(0, 1) + vowelMap.[vowel]
        elif s.Length = 2 then
            let a =
                match s with
                | "zh" -> "v"
                | "ch" -> "i"
                | "sh" -> "u"
                | _ -> failwith "never"
            a + vowelMap.[vowel]
        else
            s + vowelMap.[vowel]

