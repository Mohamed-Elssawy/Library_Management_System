module Library.WinForms.Program

open System
open System.Windows.Forms
open Library.WinForms

[<EntryPoint>]
[<STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault false
    Application.Run(new MainForm())
    0
