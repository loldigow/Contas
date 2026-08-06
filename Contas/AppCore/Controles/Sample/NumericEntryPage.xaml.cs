using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.ViewModels;
using Contas.AppCore.Views;

namespace Contas.AppCore.Controles.Sample;

public partial class NumericEntryPage : BaseView
{
	public NumericEntryPage()
	{
		InitializeComponent();
	}
}


public partial class NumericEntryViewModel : BaseViewModel
{
	[ObservableProperty]
	decimal valor;

    public NumericEntryViewModel()
    {
		Valor = 0;
    }

	[RelayCommand]
	async Task CarregueValor()
	{
		var valor = await NumericPopup.ColeteDecimal("Digite um valor", "Por favor, insira um valor numérico:", Valor);
		if(valor.HasValue)
		{
			Valor = valor.Value;
		}

    }
}