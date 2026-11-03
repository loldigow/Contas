using Core.Model;
using Core.Models;
using NewSqlLiteDB.SQLiteModels;
using System.Reflection;
using System.Xml.Linq;

namespace NewSqlLiteDB.Mapping
{
    internal static class Mapper
    {
        public static Target From<Source, Target>(Source source)
        {
            var method = typeof(Mapper)
                                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                                .FirstOrDefault(m =>
                                    m.Name == "From" &&
                                    !m.IsGenericMethod &&
                                    m.GetParameters().Length == 1 &&
                                    m.GetParameters()[0].ParameterType == typeof(Source) &&
                                    m.ReturnType == typeof(Target));

            if (method is null)
            {
                throw new InvalidOperationException(
                    $"Não existe um método From({typeof(Source).Name}) " +
                    $"em {typeof(Target).Name}.");
            }

            return (Target)method.Invoke(null, new object?[] { source })!;
        }

        public static LancamentoLiteModel From(Lancamento lancamentoLiteModel)
        {
            return new LancamentoLiteModel()
            {
                Id = lancamentoLiteModel.ID,
                CommandoID = lancamentoLiteModel.CommandoID,
                MoedaID = lancamentoLiteModel.MoedaID,
                Nome = lancamentoLiteModel.Nome,
                Descricao = lancamentoLiteModel.Descricao,
                Valor = lancamentoLiteModel.Valor,
                ValorBaixa = lancamentoLiteModel.ValorBaixa,
                DataLancamento = lancamentoLiteModel.Data,
                Baixado = lancamentoLiteModel.Baixado,
                TipoLancamento = lancamentoLiteModel.TipoLancamento,
            };
        }
        public static Lancamento From(LancamentoLiteModel lancamentoLiteModel)
        {
            return new Lancamento()
            {
                ID = lancamentoLiteModel.Id,
                CommandoID = lancamentoLiteModel.CommandoID,
                MoedaID = lancamentoLiteModel.MoedaID,
                Nome = lancamentoLiteModel.Nome,
                Descricao = lancamentoLiteModel.Descricao,
                Valor = lancamentoLiteModel.Valor,
                ValorBaixa = lancamentoLiteModel.ValorBaixa,
                Data = lancamentoLiteModel.DataLancamento,
                Baixado = lancamentoLiteModel.Baixado,
                TipoLancamento = lancamentoLiteModel.TipoLancamento,
            };
        }

        public static PerfilLiteModel From(Perfil perfil)
        {
            return new PerfilLiteModel()
            {
                Nome = perfil.Nome,
                Id = perfil.ID
            };
        }

        public static Perfil From(PerfilLiteModel perfilSqlLiteModel)
        {
            return new Perfil()
            {
                Nome = perfilSqlLiteModel.Nome,
                ID = perfilSqlLiteModel.Id
            };
        }

        public static Moeda From(MoedaLiteModel moedaLiteModel)
        {
            return new Moeda()
            {
                ID = moedaLiteModel.Id,
                Name = moedaLiteModel.Name,
                Sigla = moedaLiteModel.Sigla,
                Simbolo = moedaLiteModel.Simbolo,
            };
        }

        public static MoedaLiteModel From(Moeda moeda)
        {
            return new MoedaLiteModel()
            {
                Id = moeda.ID,
                Name = moeda.Name,
                Sigla = moeda.Sigla,
                Simbolo = moeda.Simbolo,
            };
        }
    }
}
