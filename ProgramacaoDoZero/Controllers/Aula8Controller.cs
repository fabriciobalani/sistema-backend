using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula8")]
    [ApiController]
    public class Aula8Controller : ControllerBase
    {
        [Route("olaMundo")]
        [HttpGet]
        public string OlaMundo()
        {
            var mensagem = "Olá Mundo! Eu sou uma API!";

            return mensagem;
        }
        [Route("olaMundoPersonalizado")]
        [HttpGet]
        public string OlaMundoPersonalizado(string nome)
        {

            var mensagem = "Olá " + nome + "! Eu sou uma API!";

            return mensagem;
        }

        [Route("somar")]
        [HttpGet]
        public string Somar(int valor1, int valor2)
        {

            var soma = valor1 + valor2;

            var mensagem = "O resultado é: " + soma;

            return mensagem;
        }

        [Route("media")]
        [HttpGet]
        public string Media(int valor1, int valor2)
        {

            decimal media = (valor1 + valor2) / 2;

            var mensagem = "A média é: " + media;

            return mensagem;
        }

        [Route("terreno")]
        [HttpGet]
        public string Terreno(decimal largura, decimal comprimento, decimal valorM2)
        {

            decimal area = largura * comprimento;

            decimal preco = area * valorM2;

            var mensagem = "A área do terreno é " + area + "m² " +
                "e o preço é de R$" + preco;

            return mensagem;

        }

        [Route("troco")]
        [HttpGet]
        public string Troco(decimal preco, int qtd, decimal valorRecebido)
        {

            decimal valorCompra = preco * qtd;

            decimal troco = valorRecebido - valorCompra;

            var mensagem = "O troco é de: " + troco;

            return mensagem;
        }


        [Route("pagamento")]
        [HttpGet]
        public string Pagamento(string nome, decimal valorHora, decimal horasTrab)
        {

            decimal pagamento = valorHora * horasTrab;

            var mensagem = "O pagamento para " + nome + " será de: R$" + pagamento;

            return mensagem;
        }

        [Route("consumo")]
        [HttpGet]

        public string Consumo(decimal kmRodado, decimal litrosGastos)
        {

            decimal consumo = kmRodado / litrosGastos;

            var mesagem = "O consumo médio foi de: " + consumo + "Km/Litro.";

            return mesagem;
        }
    }
    
}
