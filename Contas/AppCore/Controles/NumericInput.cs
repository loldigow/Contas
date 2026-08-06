using System.Runtime.CompilerServices; 

namespace Contas.AppCore.Controles
{
    internal class NumericInput : AppEntry
    {
        public static readonly BindableProperty CasasDecimaisProperty =
    BindableProperty.Create(nameof(CasasDecimais), typeof(int), typeof(NumericInput));


        public int CasasDecimais
        {
            get => (int)GetValue(CasasDecimaisProperty);
            set
            {
                SetValue(CasasDecimaisProperty, value);
            }
        }

        public NumericInput()
        {
            EntryTextoProtegido.Keyboard = Keyboard.Numeric; 
        }
         
    }
}
