using ProgramacaoDoZero.Common;
using ProgramacaoDoZero.Entities;
using ProgramacaoDoZero.Models;
using ProgramacaoDoZero.Repositories;
namespace ProgramacaoDoZero.Services
{
    public class UsuarioService
    {
        private string _connectionString;

        public UsuarioService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public LoginResult Login(string email, string senha)
        {
            var result = new LoginResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if(usuario != null)
            {
                //usuario existe
                if(usuario.Senha == senha)
                {

                    //senha válida
                    result.Sucesso = true;

                    result.UsuarioGuid = usuario.UsuarioGuid;
                    
                }
                else
                {
                    //senha inválida
                    result.Sucesso = false;

                    result.Mensagem = "E-mail e/ou senha inválidos!";
                }
            }
            else
            {
                //usuario NÂO existe
                result.Sucesso = false;

                result.Mensagem = "Usuário ou senha inválido(s)";   
            }

                return result;
        }

        public CadastroResult Cadastro(string nome, string sobrenome, string email, string telefone, string genero, string senha)
        {

            var result = new CadastroResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if (usuario == null)
            {
                //email não utilizado(livre)

                usuario = new Usuario();
                usuario.Nome = nome;
                usuario.Sobrenome = sobrenome;
                usuario.Telefone = telefone;
                usuario.Email = email;
                usuario.Genero = genero;
                usuario.Senha = senha;
                usuario.UsuarioGuid = Guid.NewGuid();

                var insertResult = usuarioRepository.Inserir(usuario);


                if(insertResult > 0)
                {   
                    //inseriu com sucesso
                    result.Sucesso = true;
                    result.UsuarioGuid = usuario.UsuarioGuid;
                }
                else
                {
                    //erro ao inserir
                    result.Sucesso = false;
                    result.Mensagem = "Não foi possível inserir o usuário";
                }

            }
            else
            {
                result.Sucesso = false;

                result.Mensagem = "Já existe usuário ativo para este e-mail";
            }

                return result;
        }

        public EsqueceuSenhaResult EsqueceuSenha(string email)
        {
            var result = new EsqueceuSenhaResult();
            
            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if (usuario != null)
            {
                //usuario encontrado, dispara e-mail
                var emailSender = new EmailSender();

                var assunto = "Recuperação de senha";
                var corpo = "Sua senha de acesso é " + usuario.Senha;


                emailSender.Enviar(assunto, corpo, email);

                result.Mensagem = "E-mail enviado";
                result.Sucesso = true;
            }
            else
            {
                //usuario NÂO encontrado
                result.Mensagem = "Usuário não encontrado para esse e-mail";
                result.Sucesso = false;
            }

            return result;
        }

        public Usuario ObterUsuario(Guid usuarioGuid)
        {
            var usuario = new UsuarioRepository(_connectionString).ObterUsuarioPorGuid(usuarioGuid);
            
            return usuario;
        }
    }


}
