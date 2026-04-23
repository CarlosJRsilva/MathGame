using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MathGame
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// O jogo de combinações de animais é um jogo divertido e educativo que desafia os jogadores a combinar animais em um menor tempo.
    /// O objetivo do jogo é estimular a criatividade e o pensamento crítico, permitindo que os jogadores explorem as possibilidades de combinações entre diferentes espécies.
    /// Os jogo mostra oito pares diferentes de animais misturados aleatóriamente na janela. O jogador clica em dois animais e, se eles formarem um par, desaparecerão da janela.
    /// O jogo pode incluir desafios adicionais como incluir tempo para completar as missões ou competir contra outros jogadores para ver quem consegue acertar a maior número de animais com o menor tempo.
    /// É uma ótima maneira de aprender sobre a diversidade da vida animal enquanto se diverte criando novas combinações!
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetUpGame();
        }

        private void SetUpGame()
        {
            List<string> animalEmoji = new List<string>
            {
                "🦁","🦁",
                "🐘","🐘",
                "🐶","🐶",
                "🐱","🐱",
                "🐦","🐦",
                "🐟","🐟",
                "🐴","🐴",
                "🐻","🐻"
            };

            Random random = new Random();
            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                //adionando 16 emojis de animais aleatoriamente aos TextBlocks
                //Um em cada TextBlock, garantindo que cada par de animais seja representado apenas uma vez
                int index = random.Next(animalEmoji.Count);
                string nextEmoji = animalEmoji[index];
                textBlock.Text = nextEmoji;
                animalEmoji.RemoveAt(index);
            }
        }

        // Variáveis para controlar a lógica de pares
        private TextBlock? ultimoTextBlockClicado; // Guarda o último TextBlock do par
        bool encontrandoPar = false;      // Indica se estamos à procura do segundo animal

        /// <summary>
        /// Manipula o evento de clique do Mouse em cada TextBlock de animal.
        /// Gerencia a lógica de encontrar pares: faz desaparecer se coincidirem
        /// ou reseta o primeiro se forem diferentes.
        /// </summary>
        /// <param name="sender">O TextBlock que foi clicado</param>
        /// <param name="e">Dados do evento do Mouse</param>
        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            TextBlock? textBlock = sender as TextBlock;

            if (textBlock == null)
                return;

            if (!encontrandoPar)
            {
                // Primeiro clique
                // Torna o animal invisível e guarda qual foi clicado
                textBlock.Visibility = Visibility.Hidden; // Esconder o animal clicado
                ultimoTextBlockClicado = textBlock;
                encontrandoPar = true;
            }
            else if (ultimoTextBlockClicado != null && textBlock.Text == ultimoTextBlockClicado.Text)
            {
                // Segundo clique
                // Se o texto (animal) coincidir, o segundo também desaparece
                textBlock.Visibility = Visibility.Hidden;
                encontrandoPar = false;
            }
            else
            {
                // Segundo clique
                // Se não combinarem, o primeiro animal volta a ficar visível
                if (ultimoTextBlockClicado != null)
                {
                    ultimoTextBlockClicado.Visibility = Visibility.Visible;
                }
                encontrandoPar = false;
            }
        }
    }
}