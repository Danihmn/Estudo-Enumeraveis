namespace Enumeraveis
{
    public class Pessoa
    {
        public string _primeiroNome { get; }
        public string _ultimoNome { get; }

        public Pessoa(string primeiroNome, string ultimoNome)
        {
            _primeiroNome = primeiroNome;
            _ultimoNome = ultimoNome;
        }
    }
}
