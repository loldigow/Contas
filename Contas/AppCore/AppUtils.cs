using Core.Enumeradores;

namespace Contas.AppCore
{
    internal static class AppUtils
    {
        internal static string DecidaAMelhorCor(TipoDeContaEnum tipoLancamento, bool baixado)
        {
            if (tipoLancamento ==  TipoDeContaEnum.Entrada)
            {
                return "#00c947";
            }
            if (baixado)
            {
                return "#7abf92";
            }
            return "#ff1200";
        }
    }
}
