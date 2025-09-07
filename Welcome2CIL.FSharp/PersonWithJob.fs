namespace Welcome2CIL.FSharp

open Welcome2CIL.VisualBasic

type PersonWithJob() =
    inherit Person()
    
    member val Job : string = "" with get, set

