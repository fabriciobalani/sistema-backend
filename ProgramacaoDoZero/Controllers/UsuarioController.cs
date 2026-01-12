using Microsoft.AspNetCore.Mvc;
using ProgramacaoDoZero.Models;
using ProgramacaoDoZero.Services;


namespace ProgramacaoDoZero.Controllers
{
    [Route("api/usuario")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private IConfiguration _configuration;

        public UsuarioController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [Route ("login")]
        [HttpPost]
        public LoginResult Login(LoginReq request)
        {
            var result = new LoginResult();

            if(request == null)
            {

                result.Sucesso = false;
                result.Mensagem = "Parâmetro request nulo";
            }
            else if (request.Email == "")
            {
                result.Sucesso = false;
                result.Mensagem = "E-mail obrigatório";
            }
            else if (request.Senha == "")
            {

                result.Sucesso = false;
                result.Mensagem = "Senha obrigatória";

            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");

                var usuarioService = new UsuarioService(connectionString);

                result = usuarioService.Login(request.Email, request.Senha);
            }

                return result;
        }

        [Route("cadastro")]
        [HttpPost]
        public CadastroResult Cadastro (CadastroRequest request)
        {
            var result = new CadastroResult();

            if (request == null ||
                string.IsNullOrWhiteSpace(request.Nome) ||
                string.IsNullOrWhiteSpace(request.Sobrenome) ||
                string.IsNullOrWhiteSpace(request.Telefone) ||
                string.IsNullOrWhiteSpace(request.Senha) ||
                string.IsNullOrWhiteSpace(request.Email)||
                string.IsNullOrWhiteSpace(request.Genero)){ 

                result.Sucesso = false;
                result.Mensagem = "Todos os campos são obrigatórios!";
            }
            else
            {
                //sucesso

                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");

                var usuarioService = new UsuarioService(connectionString);

                result = usuarioService.Cadastro(
                    request.Nome, request.Sobrenome, request.Email,
                    request.Telefone, request.Genero, request.Senha);
            }                      

            return result;

        }

        [Route("esqueceuSenha")]
        [HttpPost]
        public EsqueceuSenhaResult EsqueceuSenha (EsqueceuSenhaRequest request)
        {

            var result = new EsqueceuSenhaResult();

            if(request == null)
            {

                result.Sucesso = false;

                result.Mensagem = "Parâmetro request nulo";
            }
            else if(request.Email == "")
            {

                result.Sucesso = false;

                result.Mensagem = "E-mail é obrigatório"; ;
            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");

                var usuarioService = new UsuarioService(connectionString);

                result = usuarioService.EsqueceuSenha(request.Email);
                
            }                    

            return result;
        }

        [Route("obterUsuario")]
        [HttpGet]       
        public ObterUsuarioResult ObterUsuario (Guid usuarioGuid)
        {
            var result = new ObterUsuarioResult();

            if (usuarioGuid == null)
            {
                result.Mensagem = "Guid vazio";
                result.Sucesso = false;
            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");

                var usuario = new UsuarioService(connectionString).ObterUsuario(usuarioGuid);
                
                if (usuario == null)
                {

                    result.Mensagem = "Usuário inexistente";
                    result.Sucesso = false;
                }
                else
                {
                    result.Sucesso = true;
                    result.Nome = usuario.Nome;
                }
            }
                
            return result;

        }
    }
}
