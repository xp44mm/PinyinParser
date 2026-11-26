module PinyinParser.PinyinLexer

open FSharp.LexYacc

let anal: Analyzer = {
    nextStates =
        Map [
            0u,
            set [
                [
                    -7, 13311
                    19904, 19967
                    40960, 1048575
                ],
                6u
                [ 13312, 19903; 19968, 40959 ], 1u
            ]
            1u, set [ [ 91, 91 ], 2u ]
            2u, set [ [ 97, 122 ], 3u ]
            3u,
            set [
                [ 48, 57 ], 4u
                [ 93, 93 ], 5u
                [ 97, 122 ], 3u
            ]
            4u, set [ [ 93, 93 ], 5u ]
        ]
    flags =
        Map [
            1u, set [ 1uy, Accept ]
            5u, set [ 0uy, Accept ]
            6u, set [ 1uy, Accept ]
        ]
    lookbehinds = Map []
}
let actions: Map<byte, char list -> char list> =
    Map [
        0uy, fun buff -> buff
        1uy, fun buff -> buff
    ]
