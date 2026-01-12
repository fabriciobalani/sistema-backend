namespace ProgramacaoDoZero.Models
{
    public class Veiculo
    {

        //construtor
        public Veiculo()
        {

            tanqueDeCombustivel = 40;
        }
        //atributos ou propriedades
        public string cor { get; set; }

        public string marca { get; set; }

        public string modelo { get; set; }

        public string placa { get; set; }

        public int tanqueDeCombustivel { get; set; }

        //métodos
        public virtual void acelerar()
        {
            injetarCombustivel(2);
        }

        public virtual void frear()
        {

        }

        private void injetarCombustivel(int qtd)
        {
            tanqueDeCombustivel = tanqueDeCombustivel - qtd;

        }




    }
}
