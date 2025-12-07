using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// get e set    - adiciona segurança ao acessar atributos de uma classe
// atributos são variáveis dentro de uma classe que guardam dados


//-- PROPRIEDADES E ATRIBUTOS --//
// propriedades são usadas para acessar esses atributos de forma controlada
//Atributo = gaveta onde guardas os dados.
//Propriedade = puxador da gaveta, que te permite abrir/fechar de forma controlada
// ou seja o get e o set são os puxadores que te permitem acessar as gavetas (atributos) de forma segura - PROPRIEDADES
// atributos são geralmente privados (private) para proteger os dados da classe - SAO AS VARIAVEIS
// propriedades são públicas (public) para permitir o acesso controlado aos atributos - SAO OS GET E SET

//GET- usado para ler o valor de um atributo
////SET- usado para definir ou modificar o valor de um atributo
///GET e SET - adiciona segurança aos campos por encapsulamento
/// A palavra value no set representa o valor que está sendo atribuído ao atributo
// encapsulamento - proteger os dados internos de uma classe, permitindo acesso controlado através de propriedades
// encapsulamento é um dos pilares da programação orientada a objetos (POO)
// encapsulamento ajuda a manter a integridade dos dados e a evitar acessos indevidos
// encapsulmento é usado para esconder os detalhes internos de uma classe, expondo apenas o necessário através de propriedades e métodos públicos


namespace ConsoleAppRodrigo_Get_Set
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro carro1 = new Carro();
            // Usando o setter para definir o modelo do carro
            carro1.Modelo = "Toyota Corolla";
            // Usando o getter para ler o modelo do carro
            Console.WriteLine("Modelo do carro: " + carro1.Modelo);
            Console.ReadKey();
        }
    }
    class Carro
    {
        // Atributo privado - é inacessível fora da classe Carro - MENSAGEM 
        private string modelo;
        // Propriedade pública para acessar o atributo modelo
        public string Modelo //- GARRAFA
        {
            get { return modelo; } // Getter para ler o valor do atributo
            set { modelo = value; } // Setter para definir o valor do atributo
        }
    }
}
