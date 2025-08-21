using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Reservas.Api.Models;


namespace Reservas.Testes.MockData
{
    public class ReservasMockData
    {
        public static List<Reserva> GetReservas()
        {
            return new List<Reserva>() {
                new Reserva {ReservaId = 1, Nome="Kauê", InicioLocacao = "São Paulo", FimLocacao = "São Vicente"},
                new Reserva {ReservaId = 2, Nome="Laura", InicioLocacao = "São Paulo", FimLocacao = "Recife"},
                new Reserva {ReservaId = 3, Nome="Alícia", InicioLocacao = "Recife", FimLocacao = "São Paulo"}
            };
        }

    }
}
