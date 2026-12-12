using FluentAssertions;
using InlammningUseCase.Domain.Users;

namespace InlammningUseCase.Domain.Tests;

/// <summary>
/// Taket för inloggningsförsök (vecka 4, Övning 13). Reglerna är tidsberoende,
/// och tiden är ett värde man skickar in – inte <c>DateTimeOffset.UtcNow</c>.
/// Annars går en låsning på femton minuter inte att testa utan att vänta i
/// femton minuter.
/// </summary>
public class LoginAttemptTests
{
    private static readonly DateTimeOffset Nu = new(2026, 12, 13, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Ett_nytt_forsok_ar_inte_last()
    {
        var försök = new LoginAttempt("sam@volvopenta.example");

        försök.ÄrLåst(Nu).Should().BeFalse();
        försök.Missar.Should().Be(0);
    }

    [Fact]
    public void Fyra_missar_laser_inte()
    {
        var försök = new LoginAttempt("sam@volvopenta.example");

        for (var i = 0; i < LoginAttempt.MaxFörsök - 1; i++)
            försök.RegistreraMiss(Nu.AddSeconds(i));

        försök.ÄrLåst(Nu).Should().BeFalse();
        försök.Missar.Should().Be(LoginAttempt.MaxFörsök - 1);
    }

    [Fact]
    public void Den_femte_missen_laser()
    {
        var försök = new LoginAttempt("sam@volvopenta.example");

        for (var i = 0; i < LoginAttempt.MaxFörsök; i++)
            försök.RegistreraMiss(Nu.AddSeconds(i));

        försök.ÄrLåst(Nu.AddSeconds(LoginAttempt.MaxFörsök)).Should().BeTrue();
    }

    [Fact]
    public void Lasningen_slapper_nar_lastiden_gatt_ut()
    {
        var försök = new LoginAttempt("sam@volvopenta.example");

        for (var i = 0; i < LoginAttempt.MaxFörsök; i++)
            försök.RegistreraMiss(Nu);

        försök.ÄrLåst(Nu + LoginAttempt.Låstid - TimeSpan.FromSeconds(1)).Should().BeTrue();
        försök.ÄrLåst(Nu + LoginAttempt.Låstid + TimeSpan.FromSeconds(1)).Should().BeFalse();
    }

    /// <summary>
    /// Nästa låsning ska kräva lika många nya försök, inte ett enda. Annars
    /// blir kontot i praktiken permanent låst efter den första låsningen.
    /// </summary>
    [Fact]
    public void Raknaren_nollstalls_nar_lasningen_slar_till()
    {
        var försök = new LoginAttempt("sam@volvopenta.example");

        for (var i = 0; i < LoginAttempt.MaxFörsök; i++)
            försök.RegistreraMiss(Nu);

        försök.Missar.Should().Be(0);
    }

    /// <summary>
    /// Den som skriver fel i dag och fel igen om en timme är inte mitt i ett
    /// angrepp. Utan fönstret summeras felstavningar över en hel dag ihop till
    /// en låsning som ingen förstår.
    /// </summary>
    [Fact]
    public void En_miss_utanfor_fonstret_borjar_om()
    {
        var försök = new LoginAttempt("sam@volvopenta.example");

        försök.RegistreraMiss(Nu);
        försök.RegistreraMiss(Nu.AddMinutes(1));
        försök.Missar.Should().Be(2);

        försök.RegistreraMiss(Nu + LoginAttempt.Fönster + TimeSpan.FromMinutes(5));
        försök.Missar.Should().Be(1, "fönstret hade gått ut, så räkningen börjar om");
    }

    [Fact]
    public void En_lyckad_inloggning_nollstaller_allt()
    {
        var försök = new LoginAttempt("sam@volvopenta.example");

        for (var i = 0; i < LoginAttempt.MaxFörsök; i++)
            försök.RegistreraMiss(Nu);

        försök.Nollställ();

        försök.ÄrLåst(Nu).Should().BeFalse();
        försök.Missar.Should().Be(0);
        försök.SenasteMissen.Should().BeNull();
    }

    [Fact]
    public void Aterstaende_tid_ar_noll_nar_kontot_inte_ar_last()
    {
        var försök = new LoginAttempt("sam@volvopenta.example");

        försök.ÅterstårAvLåsning(Nu).Should().Be(TimeSpan.Zero);

        for (var i = 0; i < LoginAttempt.MaxFörsök; i++)
            försök.RegistreraMiss(Nu);

        försök.ÅterstårAvLåsning(Nu).Should().Be(LoginAttempt.Låstid);
        försök.ÅterstårAvLåsning(Nu + LoginAttempt.Låstid).Should().Be(TimeSpan.Zero);
    }
}
