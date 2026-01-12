namespace ProgramacaoDoZero.Models
{
    public class Carro : Veiculo
    {
        public Carro()
        {

            qtdRodas = 4;
        }
        public int qtdRodas { get; set; }

        public override void acelerar()
        {

            injetarCombustivel(4);
        }

        private void injetarCombustivel(int qtd)
        {

            base.tanqueDeCombustivel = base.tanqueDeCombustivel - qtd;
        }
    }
}
