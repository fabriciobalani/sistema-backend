using Microsoft.AspNetCore.Mvc;
using ProgramacaoDoZero.Models;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula11")]
    [ApiController]
    public class Aula11Controller : ControllerBase
    {

        [Route("obterVeiculo")]
        [HttpGet]
        public Veiculo obterVeiculo()
        {
            
            var meuVeiculo = new Veiculo();

            meuVeiculo.cor = "prata";

            meuVeiculo.marca = "Chevrolet";

            meuVeiculo.modelo = "Cruze";

            meuVeiculo.placa = "AAH2548";

            meuVeiculo.acelerar();

            return meuVeiculo;
        }

        [Route("obterCarro")]
        public Carro obterCarro()
        {

            var meuCarro = new Carro();

            meuCarro.marca = "Honda";

            meuCarro.cor = "branca";

            meuCarro.modelo = "Civic";

            meuCarro.placa = "AAH-2550";

            return meuCarro;
        }


        [Route("obterMoto")]
        [HttpGet]
        public Moto obterMoto()
        {

            var minhaMoto = new Moto();

            minhaMoto.marca = "Yamaha";

            minhaMoto.modelo = "R1";

            minhaMoto.cor = "Vermelha";

            minhaMoto.placa = "YZF-5850";
                        
            return minhaMoto;
        }
    }
}
