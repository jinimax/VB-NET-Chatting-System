Module Program
    Sub Main()
        ' Initialize settings
        Config.AppSettings.LoadSettings()
        Utils.Logger.Initialize(Config.AppSettings.LogFilePath)

        Utils.Logger.LogInfo("=== VB.NET Chat Server Started ===")
        Utils.Logger.LogInfo("Server Port: " & Config.Constants.SERVER_PORT)
        Utils.Logger.LogInfo("Max Connections: " & Config.Constants.MAX_CONNECTIONS)

        ' Create and start server
        Dim server As New Core.ServerManager(Config.Constants.SERVER_PORT)
        
        ' Handle console events
        AddHandler Console.CancelKeyPress, AddressOf OnConsoleExit

        ' Start the server
        server.Start()
    End Sub

    Private Sub OnConsoleExit(sender As Object, e As ConsoleCancelEventArgs)
        Utils.Logger.LogInfo("Server shutting down...")
        e.Cancel = True
    End Sub
End Module