// Run by balance.ps1 in the editor. The bot itself is in Assets/CouchDuck/Editor/Balance.
public static class RunBalance
{
    public static string Run() => CouchDuck.Editor.Balance.BalanceReport.Make("LEVEL", GAMES);
}
