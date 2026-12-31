using V0XCleaner.Services.Startup;
using Xunit;

namespace V0XCleaner.Tests;

public class StartupAdvisorTests
{
    private const string RunKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run";

    [Fact]
    public void Programme_connu_reconnu_sans_tenir_compte_de_la_casse()
    {
        var advice = StartupAdvisor.Describe(@"C:\x\DISCORD.EXE", "", RunKey);
        Assert.StartsWith("Discord", advice.Purpose);
        Assert.StartsWith("Non, facultatif", advice.Advice);
    }

    [Fact]
    public void Assistant_Logitech_lance_par_rundll32_est_reconnu()
    {
        var advice = StartupAdvisor.Describe(@"C:\Windows\system32\rundll32.exe",
            @"C:\Windows\system32\rundll32.exe C:\Windows\System32\LogiLDA.dll,LogiFetch", RunKey);
        Assert.Contains("Logitech", advice.Purpose);
    }

    [Fact]
    public void Tache_de_Windows_a_garder()
    {
        var advice = StartupAdvisor.Describe(@"C:\Windows\system32\cmd.exe", "", @"\Microsoft\Windows\Hotpatch\Monitoring");
        Assert.Contains("hotpatch", advice.Purpose);
    }

    [Fact]
    public void Tache_de_Windows_inconnue_nomme_son_groupe()
    {
        var advice = StartupAdvisor.Describe("", "", @"\Microsoft\Windows\Exemple\Inconnue");
        Assert.Contains("Exemple", advice.Purpose);
        Assert.StartsWith("Laissez-la activée", advice.Advice);
    }

    [Fact]
    public void Services_connus_et_inconnus()
    {
        Assert.Contains("Google", StartupAdvisor.DescribeService("GoogleUpdaterService160.0.1.0", "Google LLC").Purpose);
        Assert.Contains("Steam", StartupAdvisor.DescribeService("Steam Client Service", "").Purpose);
        Assert.StartsWith("Inconnu", StartupAdvisor.DescribeService("mystere", "").Advice);
    }

    [Fact]
    public void Recherche_Web_seulement_pour_un_element_inconnu_et_sans_chemin()
    {
        var unknown = StartupAdvisor.Describe(@"C:\Users\moi\mystere.exe", "", RunKey);
        Assert.Contains("mystere.exe", unknown.SearchUri!.AbsoluteUri);
        Assert.DoesNotContain("moi", unknown.SearchUri.AbsoluteUri);
        Assert.NotNull(StartupAdvisor.DescribeService("mystere", "").SearchUri);
        Assert.Null(StartupAdvisor.Describe(@"C:\x\Discord.exe", "", RunKey).SearchUri);
        Assert.Null(StartupAdvisor.DescribeService("Steam Client Service", "").SearchUri);
    }

    [Fact]
    public void Programme_inconnu_jamais_annonce_facultatif()
    {
        var advice = StartupAdvisor.Describe(@"C:\x\mystere.exe", "", RunKey, "Outil Mystère");
        Assert.Contains("Outil Mystère", advice.Purpose);
        Assert.StartsWith("Inconnu", advice.Advice);
    }
}
