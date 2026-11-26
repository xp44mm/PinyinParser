module PinyinParser.Dir

open System.IO

let solutionPath = DirectoryInfo(__SOURCE_DIRECTORY__).Parent.FullName

let master = Path.Combine(solutionPath,"PinyinParser")


