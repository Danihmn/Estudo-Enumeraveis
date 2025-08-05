using System.Collections;

namespace Enumeraveis
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region Classe de pessoas
            Pessoas pessoas = new Pessoas();

            foreach (var pessoa in pessoas)
            {
                Console.WriteLine(pessoa._primeiroNome + " " + pessoa._ultimoNome);
            }
            #endregion

            Console.WriteLine("\n---------------------------------------------------------------------\n");

            #region Classe de animais
            Animal[] animal = new Animal[2] {
                new Animal("Leão"),
                new Animal("Tamanduá")
            };

            Animais animais = new Animais(animal);

            foreach (var a in animais)
            {
                Console.WriteLine(a._nome);
            }
            #endregion
        }
    }

    #region Pessoas
    public class Pessoas : IEnumerable<Pessoa>
    {
        public IEnumerator<Pessoa> GetEnumerator()
        {
            yield return new Pessoa("Daniel Eduardo", "Pratta Bezerra");
            yield return new Pessoa("Ana Clara", "Frasom Torquato");
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
    #endregion

    #region Animais
    public class Animais : IEnumerable<Animal>
    {
        public Animal[] _animais;

        public Animais(Animal[] animais)
        {
            _animais = new Animal[animais.Length];

            for (int i = 0; i < animais.Length; i++)
            {
                _animais[i] = animais[i];
            }
        }

        public IEnumerator<Animal> GetEnumerator()
        {
            foreach (var animal in _animais)
            {
                yield return animal;
            }

        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
    #endregion
}