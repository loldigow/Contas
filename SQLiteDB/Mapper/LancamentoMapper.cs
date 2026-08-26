using Core.Model;
using SQLiteDB.SQLiteModels;

namespace SQLiteDB.Mapper
{
    public static class LancamentoMapper
    {
        internal static Lancamento FromLancamentoLiteModel(LancamentoLiteModel lancamento)
        {
            return new Lancamento
            {
                ID = lancamento.Id,
                Nome = lancamento.Nome,
                Descricao = lancamento.Descricao,
                Valor = lancamento.Valor,
                Data = lancamento.DataLancamento,
                Baixado = lancamento.Baixado,
                ValorBaixa = lancamento.ValorBaixa,
                TipoLancamento = lancamento.TipoLancamento,
                CommandoID = lancamento.CommandoID,
                MoedaID = lancamento.MoedaID
            };
        }
        internal static LancamentoLiteModel FromLancamento(Lancamento lancamento)
        {
            return new LancamentoLiteModel()
            {
                Id = lancamento.ID,
                Nome = lancamento.Nome,
                Descricao = lancamento.Descricao,
                Valor = lancamento.Valor,
                DataLancamento = lancamento.Data.Date,
                Baixado = lancamento.Baixado,
                ValorBaixa = lancamento.ValorBaixa,
                TipoLancamento = lancamento.TipoLancamento,
                CommandoID = lancamento.CommandoID,
                MoedaID = lancamento.MoedaID
            };
        }
    }
}
