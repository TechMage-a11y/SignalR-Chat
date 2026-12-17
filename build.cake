var solution = "SignalR-Chat.slnx";

Task("Clean")
    .Does(() =>
    {
        CleanDirectory("artifacts");
    });

Task("Restore")
    .Does(() =>
    {
        DotNetRestore(solution);
    });

Task("Build")
    .IsDependentOn("Clean")
    .IsDependentOn("Restore")
    .Does(() =>
    {
        DotNetBuild(solution, new DotNetBuildSettings
        {
            Configuration = "Release"
        });
    });

Task("Web-Clients")
    .Does(() =>
    {
        Information("Сборка web-клиента через npm/vite в src/Chat.Client.Web");
        var exit = IsRunningOnWindows()
            ? StartProcess("cmd.exe", new ProcessSettings
            {
                Arguments = "/c npm run build",
                WorkingDirectory = "src/Chat.Client.Web"
            })
            : StartProcess("npm", new ProcessSettings
            {
                Arguments = "run build",
                WorkingDirectory = "src/Chat.Client.Web"
            });
        if (exit != 0) throw new Exception($"npm завершился с кодом {exit}");
    });

Task("Default")
    .IsDependentOn("Build")
    .IsDependentOn("Web-Clients");

RunTarget(Argument("target", "Default"));
