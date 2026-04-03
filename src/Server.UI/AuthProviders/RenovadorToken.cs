using System.Timers;
using Timer = System.Timers.Timer;

namespace CleanArchitecture.Blazor.Server.UI.AuthProviders;

public class RenovadorToken : IDisposable
{
    private readonly ILoginService loginService;

    public RenovadorToken(ILoginService loginService)
    {
        this.loginService = loginService;
    }

    Timer? timer;

    //public void Iniciar()
    //{
    //    timer = new Timer();
    //    timer.Interval = 1000 * 60 * 10; // 4 minutos
    //    //timer.Interval = 1000 * 5; // 5 segundos
    //    timer.Elapsed += Timer_Elapsed;
    //    timer.Start();
    //}

    //private void Timer_Elapsed(object? sender, ElapsedEventArgs e)
    //{
    //    loginService.ManejarRenovacionToken();
    //}

    public void Dispose()
    {
        timer?.Dispose();
    }
}
