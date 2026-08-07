namespace Contas.AppCore.Controles
{
    public class BasePopup : Mopups.Pages.PopupPage
    {
        public BasePopup()
        {
            AutomationId = Guid.NewGuid().ToString();
        }
        async public Task Show()
        {
            await Mopups.Services.MopupService.Instance.PushAsync(this);
        }

        public async Task Close()
        {
            if (Mopups.Services.MopupService.Instance.PopupStack.Any(x => x.AutomationId == this.AutomationId))
            { 
                while (true)
                {
                    var ultimoPopup = Mopups.Services.MopupService.Instance.PopupStack.LastOrDefault();
                    if (ultimoPopup is BasePopup popup)
                    {
                        if (popup.AutomationId == this.AutomationId)
                        {
                            await Mopups.Services.MopupService.Instance.PopAsync();
                            return;
                        }
                    }
                    else
                    {
                        await Mopups.Services.MopupService.Instance.PopAsync();
                    }
                    await Task.Delay(500);
                }
            }
        }
    }
}
