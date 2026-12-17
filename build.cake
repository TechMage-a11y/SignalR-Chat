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
        Information("Сборка web-клиента через npm/vite выполняется отдельной командой npm run build в src/Chat.Client.Web");
        var exit = StartProcess("npm", "run build --prefix src/Chat.Client.Web");
        if (exit != 0) throw new Exception($"npm завершился с кодом {exit}");
    });

Task("Default")
    .IsDependentOn("Build")
    .IsDependentOn("Web-Clients");

RunTarget(Argument("target", "Default"));
