using V0XCleaner.Services.Startup;

namespace V0XCleaner.Tests;

public class SoftwareAdvisorTests
{
    [Fact]
    public void Composant_partage_a_garder()
    {
        var advice = SoftwareAdvisor.DescribeProgram("Microsoft Visual C++ 2012 Redistributable (x64) - 11.0.61030");
        Assert.StartsWith("Mieux vaut le garder", advice.Advice);
    }

    [Theory]
    [InlineData("Git", "Git, un outil")]
    [InlineData("Microsoft.WindowsCalculator", "La calculatrice")]
    [InlineData("NVIDIA Pilote graphique 621.40", "Pilote de la carte graphique")]
    public void Programmes_reconnus(string name, string start) =>
        Assert.StartsWith(start, SoftwareAdvisor.DescribeProgram(name).Purpose);

    [Theory]
    [InlineData("Digital Gadget")]
    [InlineData("Operator Console")]
    public void Nom_inconnu_non_confondu_et_jamais_annonce_superflu(string name)
    {
        var advice = SoftwareAdvisor.DescribeProgram(name);
        Assert.StartsWith("Ne le désinstallez pas", advice.Advice);
        Assert.NotNull(advice.SearchUri);
    }

    [Theory]
    [InlineData("Microsoft.Windows.LockApp")]
    [InlineData("Composant Windows (E2A4F912-2574-4A75-9BB0-0D023378592B)")]
    public void Composant_integre_a_Windows(string name) =>
        Assert.StartsWith("Gardez-le", SoftwareAdvisor.DescribeProgram(name).Advice);

    [Fact]
    public void Pilote_installe_et_mise_a_jour()
    {
        Assert.StartsWith("Oui", SoftwareAdvisor.DescribeDriver("Carte", "DISPLAY", isUpdate: false).Advice);
        Assert.StartsWith("Pas obligatoire", SoftwareAdvisor.DescribeDriver("Carte", "Net", isUpdate: true).Advice);
    }

    [Fact]
    public void Categorie_vague_le_titre_renseigne() =>
        Assert.Contains("Bluetooth", SoftwareAdvisor.DescribeDriver("Intel Corporation Bluetooth Driver Update", "OtherHardware", true).Purpose);

    [Fact]
    public void Processus_de_Windows_et_inconnu()
    {
        Assert.StartsWith("Non", SoftwareAdvisor.DescribeProcess("explorer").Advice);
        Assert.StartsWith("Dans le doute", SoftwareAdvisor.DescribeProcess("mystere").Advice);
    }
}
