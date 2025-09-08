using Microsoft.VisualBasic.Logging;

namespace Recursividad
{
    public partial class Form1 : Form
    {
        int maxNumerosNaturales = 5;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnresultado_Click(object sender, EventArgs e)
        {
            int numNaturalesEncontrados = 0;

            string texto = txtnumeros.Text;
            int resultadoSuma = encontrarYSumar(texto, numNaturalesEncontrados, -1);
            MessageBox.Show("El total de la suma de los primeros 5 numeros es = " + resultadoSuma);
        }

        //Generar la funcion recursiva 
        public int encontrarYSumar(string _texto, int _numNaturalesEncontrados, int _indice)
        {
            int suma = 0; 
            
            //Validaciones de parámetros para detectar el numero en el texto
            //Se rompe cuando el indice llega al final del texto o cuando se encontraron los primeros 5 numeros
            if (_indice < _texto.Length && _numNaturalesEncontrados < maxNumerosNaturales)
            {
                _indice++;//incrementar indice
                if (char.IsDigit(_texto[_indice]))//validar el caracter en e indice indicado para determinar si es un numero
                {
                    _numNaturalesEncontrados++;//incrementar contador de numeros encontrados
                    suma = Convert.ToInt32(_texto[_indice].ToString());//asignar al valor de suma el numero encontrado
                }
            }
            else
            {//la condicion ya no se cumple, empezar a devolver los numeros encontrados
                return suma;
            }

            //incrementar a la variable suma el valor devuelto en cada ciclo de la funcion recursiva
            suma += encontrarYSumar(_texto, _numNaturalesEncontrados, _indice);

            //devolver el valor encontrado (o no encontrado "0")
            return suma;
        }
    }
}
