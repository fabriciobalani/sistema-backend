namespace ProgramacaoDoZero.Models
{
    public class Moto : Veiculo
    {
        public Moto()
        {

            tanqueDeCombustivel = 15;

            qtdRodas = 2;
        }

        public int qtdRodas { get; set; }

        public override void acelerar()
        {

            injetarCombustivel(2);
        }

        private void injetarCombustivel(int qtd)
        {

            base.tanqueDeCombustivel = base.tanqueDeCombustivel - qtd;
        }
    }
}
